using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;

/// <summary>
///     A <see cref="DelegatingHandler" /> that signs outgoing requests with AWS Signature Version 4 so they
///     can be authenticated by AWS services such as Route 53.
/// </summary>
/// <seealso href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_sigv.html" />
public sealed class AwsSigV4Handler : DelegatingHandler
{
    /// <summary>
    ///     The <see cref="HttpRequestOptionsKey{TValue}" /> used to pass per-request <see cref="Route53Credential" />
    ///     instances into <see cref="AwsSigV4Handler" />.
    /// </summary>
    internal static readonly HttpRequestOptionsKey<Route53Credential> CredentialOptionKey = new("Route53.Credential");

    /// <summary>
    ///     The logger used to record signing and non-success response diagnostics.
    /// </summary>
    private readonly ILogger<AwsSigV4Handler> _logger;

    /// <summary>
    ///     The options monitor providing the current AWS credentials, region, and service settings used to sign requests.
    /// </summary>
    private readonly IOptionsMonitor<AwsSigV4Options> _optionsMonitor;

    /// <summary>
    ///     The time provider used to obtain the UTC timestamp for SigV4 request signing.
    /// </summary>
    private readonly TimeProvider _timeProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="AwsSigV4Handler" /> class.
    /// </summary>
    /// <param name="logger">The logger used for diagnostics.</param>
    /// <param name="optionsMonitor">The options monitor providing credentials, region, and service settings used to sign requests.</param>
    /// <param name="timeProvider">
    ///     Optional <see cref="TimeProvider" /> used to obtain the signing timestamp; defaults to <see cref="TimeProvider.System" />.
    /// </param>
    public AwsSigV4Handler(ILogger<AwsSigV4Handler> logger, IOptionsMonitor<AwsSigV4Options> optionsMonitor,
        TimeProvider? timeProvider = null)
    {
        _logger = logger;
        _optionsMonitor = optionsMonitor;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>
    ///     Adds the <c>x-amz-date</c>, <c>x-amz-content-sha256</c>, optional <c>x-amz-security-token</c> and
    ///     <c>Authorization</c> headers to <paramref name="request" />, then forwards it to the inner handler.
    /// </summary>
    /// <param name="request">The request to sign. Its <see cref="HttpRequestMessage.RequestUri" /> must be an absolute URI.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The response from the inner handler.</returns>
    /// <exception cref="InvalidOperationException">
    ///     <paramref name="request" /> does not have an absolute <see cref="HttpRequestMessage.RequestUri" />.
    /// </exception>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (!request.Options.TryGetValue(CredentialOptionKey, out Route53Credential? credential))
        {
            throw new InvalidOperationException("Route 53 request is missing per-request credentials");
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        String amzDate = now.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        String dateStamp = now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

        Byte[] body = request.Content switch
        {
            { } httpContent => await httpContent
                .ReadAsByteArrayAsync(cancellationToken)
                .ConfigureAwait(false),
            null => []
        };
        String payloadHash = Hex(SHA256.HashData(body));
        Uri uri = request.RequestUri switch
        {
            { IsAbsoluteUri: true } value => value,
            _ => throw new InvalidOperationException("The request must have an absolute RequestUri to be signed.")
        };

        AwsSigV4Options options = _optionsMonitor.CurrentValue;

        // Omit default ports, preserve non-default ports, exclude `user:pass@`, keep IPv6 brackets (vs `Uri.Host`)
        String host = uri.Authority;
        request.Headers.Host = host;
        request.Headers.TryAddWithoutValidation("x-amz-date", amzDate);
        request.Headers.TryAddWithoutValidation("x-amz-content-sha256", payloadHash);
        if (!String.IsNullOrEmpty(options.SessionToken))
            request.Headers.TryAddWithoutValidation("x-amz-security-token", options.SessionToken);

        // Signed headers: host + x-amz-* (lowercase, sorted)
        SortedDictionary<String, String> headers = new(StringComparer.Ordinal)
        {
            ["host"] = host,
            ["x-amz-content-sha256"] = payloadHash,
            ["x-amz-date"] = amzDate
        };
        if (!String.IsNullOrEmpty(options.SessionToken)) headers["x-amz-security-token"] = options.SessionToken;

        String canonicalRequest =
            GetCanonicalRequest(request.Method, uri, headers, payloadHash, out String signedHeaders);

        String scope = String.Join('/', dateStamp, options.Region, options.Service, "aws4_request");
        Byte[] requestHash = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequest));
        String stringToSign = String.Join('\n', "AWS4-HMAC-SHA256", amzDate, scope, Hex(requestHash));

        Byte[] secret = Encoding.UTF8.GetBytes("AWS4" + credential.SecretAccessKey);
        Byte[] dateKey = Hmac(secret, dateStamp);
        Byte[] regionKey = Hmac(dateKey, options.Region);
        Byte[] serviceKey = Hmac(regionKey, options.Service);
        Byte[] signingKey = Hmac(serviceKey, "aws4_request");
        Byte[] signatureBytes = Hmac(signingKey, stringToSign);
        String signature = Hex(signatureBytes);

        String authorizationValue =
            $"AWS4-HMAC-SHA256 Credential={credential.AccessKeyId}/{scope}, SignedHeaders={signedHeaders}, Signature={signature}";
        request.Headers.TryAddWithoutValidation("Authorization", authorizationValue);

        HttpResponseMessage response = await base
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        if (response.IsSuccessStatusCode) return response;

        String responseBody = await response.Content
            .ReadAsStringAsync(cancellationToken)
            .ConfigureAwait(false);
        _logger.LogWarning("{Method} {Uri} returned {StatusCode}: {Body}", request.Method, uri,
            (Int32)response.StatusCode, responseBody);
        return response;
    }

    /// <summary>
    ///     Builds the SigV4 canonical request: the HTTP method, canonical URI, canonical query string, canonical
    ///     headers, signed header names and payload hash, each separated by a newline.
    /// </summary>
    /// <remarks>
    ///     Each canonical header line ends with a newline, which produces the blank line that precedes the signed
    ///     header list. The URI path is used as-is, since Route 53 paths need no additional encoding.
    ///     See
    ///     <see
    ///         href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_sigv-create-signed-request.html#create-canonical-request" />
    ///     .
    /// </remarks>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="uri">The request URI.</param>
    /// <param name="headers">The headers to sign, keyed by lowercase name and sorted by name.</param>
    /// <param name="payloadHash">The lowercase hexadecimal SHA-256 hash of the request body.</param>
    /// <param name="signedHeaders">
    ///     When this method returns, the semicolon-delimited list of signed header names, which must also appear
    ///     in the <c>SignedHeaders</c> component of the <c>Authorization</c> header.
    /// </param>
    /// <returns>The canonical request string to be hashed into the string to sign.</returns>
    private static String GetCanonicalRequest(HttpMethod method, Uri uri, SortedDictionary<String, String> headers,
        String payloadHash, out String signedHeaders)
    {
        signedHeaders = String.Join(';', headers.Keys);

        String canonicalHeaders = String.Concat(headers.Select(header => $"{header.Key}:{header.Value.Trim()}\n"));
        String canonicalRequest = String.Join('\n', method.Method, uri.AbsolutePath, GetCanonicalQuery(uri),
            canonicalHeaders, signedHeaders, payloadHash);

        return canonicalRequest;
    }

    /// <summary>
    ///     Builds the canonical query string for the SigV4 canonical request: each parameter name and value is
    ///     URI-encoded, the pairs are sorted by name (then value) using ordinal comparison, and they are joined as
    ///     <c>name=value</c> with '&amp;'. A parameter without a value is emitted as <c>name=</c>.
    /// </summary>
    /// <remarks>
    ///     See
    ///     <see
    ///         href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_sigv-create-signed-request.html#create-canonical-request" />
    ///     (CanonicalQueryString).
    /// </remarks>
    /// <param name="uri">The request URI whose query string is canonicalized.</param>
    /// <returns>The canonical query string, or an empty string when the URI has no query.</returns>
    private static String GetCanonicalQuery(Uri uri)
    {
        IEnumerable<String> value = uri.Query
            // Trim the query parameter string's leading '?' value
            .TrimStart('?')
            // Split the query string into individual query parameter strings by splitting on '&' character
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            // Map each query parameter string to a key-value pair by splitting by '=' character
            .Select(queryParameter => queryParameter.Split('=', 2))
            // Map each split query parameter to a key and value
            .Select(queryParameters => (
                K: Uri.EscapeDataString(Uri.UnescapeDataString(queryParameters[0])),
                V: Uri.EscapeDataString(Uri.UnescapeDataString(queryParameters.Length switch
                {
                    > 1 => queryParameters[1],
                    _ => String.Empty
                })))
            )
            // Order the query parameter key-value pairs by key, then by value
            .OrderBy(pair => pair.K, StringComparer.Ordinal).ThenBy(pair => pair.V, StringComparer.Ordinal)
            // Map each query parameter key-value pair to a key=value string
            .Select(pair => String.Join('=', pair.K, pair.V));
        // Join the query parameter key-value pairs by joining on '&' character
        return String.Join('&', value);
    }

    /// <summary>
    ///     Computes an HMAC-SHA256 of <paramref name="data" /> (UTF-8 encoded) using <paramref name="key" />.
    ///     Chained to derive the SigV4 signing key and to produce the final signature.
    /// </summary>
    /// <remarks>
    ///     See
    ///     <see
    ///         href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_sigv-create-signed-request.html#derive-signing-key" />
    ///     .
    /// </remarks>
    /// <param name="key">The HMAC key.</param>
    /// <param name="data">The text to authenticate.</param>
    /// <returns>The raw 32-byte HMAC.</returns>
    private static Byte[] Hmac(Byte[] key, String data)
    {
        return HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(data));
    }

    /// <summary>
    ///     Converts bytes to a lowercase hexadecimal string, the encoding SigV4 requires for hashes and the final signature.
    /// </summary>
    /// <param name="key">The bytes to encode.</param>
    /// <returns>The lowercase hexadecimal representation of <paramref name="key" />.</returns>
    private static String Hex(Byte[] key)
    {
        return Convert.ToHexStringLower(key);
    }
}
