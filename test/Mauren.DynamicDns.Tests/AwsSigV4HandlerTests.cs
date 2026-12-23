using System.Net;
using System.Security.Cryptography;
using System.Text;
using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace Mauren.DynamicDns.Tests;

[TestClass]
public sealed class AwsSigV4HandlerTests
{
    private const String AccessKeyId = "AKIDEXAMPLE";
    private const String SecretAccessKey = "wJalrXUtnFEMI/K7MDENG+bPxRfiCYEXAMPLEKEY";
    private static readonly DateTimeOffset FixedUtcNow = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

    private static AwsSigV4Options CreateOptions(String? sessionToken = null)
    {
        return new AwsSigV4Options
        {
            SessionToken = sessionToken,
            Region = "us-east-1",
            Service = "route53"
        };
    }

    private static async Task<HttpRequestMessage> SendAsync(HttpRequestMessage request, AwsSigV4Options options,
        TimeProvider? timeProvider = null)
    {
        request.Options.Set(AwsSigV4Handler.CredentialOptionKey, new Route53Credential(AccessKeyId, SecretAccessKey));
        CapturingHandler inner = new();
        AwsSigV4Handler handler = new(NullLogger<AwsSigV4Handler>.Instance,
                new StaticOptionsMonitor<AwsSigV4Options>(options),
                timeProvider ?? new FakeTimeProvider(FixedUtcNow))
            { InnerHandler = inner };
        using HttpMessageInvoker invoker = new(handler);

        await invoker.SendAsync(request, CancellationToken.None);

        return inner.Request!;
    }

    [TestMethod]
    public async Task SendAsync_AddsRequiredSigningHeaders()
    {
        using HttpRequestMessage request = new(HttpMethod.Get,
            "https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset");

        HttpRequestMessage sent = await SendAsync(request, CreateOptions());

        Assert.AreEqual("route53.amazonaws.com", sent.Headers.Host);
        Assert.AreEqual("20260102T030405Z", sent.Headers.GetValues("x-amz-date").Single());
        Assert.IsTrue(sent.Headers.Contains("x-amz-content-sha256"));
        Assert.IsTrue(sent.Headers.Contains("Authorization"));
        Assert.IsFalse(sent.Headers.Contains("x-amz-security-token"));
    }

    [TestMethod]
    public async Task SendAsync_NonDefaultPort_IncludesPortInHostHeaderAndSignature()
    {
        const String url = "http://localhost:4566/2013-04-01/hostedzone/Z123/rrset";
        using HttpRequestMessage request = new(HttpMethod.Get, url);

        HttpRequestMessage sent = await SendAsync(request, CreateOptions());

        Assert.AreEqual("localhost:4566", sent.Headers.Host);
        String amzDate = sent.Headers.GetValues("x-amz-date").Single();
        String expected = ComputeSignature(new Uri(url), "GET", amzDate, null);
        StringAssert.Contains(sent.Headers.GetValues("Authorization").Single(), $"Signature={expected}");
    }

    [TestMethod]
    public async Task SendAsync_EmptyBody_UsesHashOfEmptyPayload()
    {
        using HttpRequestMessage request = new(HttpMethod.Get,
            "https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset");

        HttpRequestMessage sent = await SendAsync(request, CreateOptions());

        Assert.AreEqual(
            "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
            sent.Headers.GetValues("x-amz-content-sha256").Single());
    }

    [TestMethod]
    public async Task SendAsync_WithBody_UsesHashOfBody()
    {
        const String body = "<ChangeResourceRecordSetsRequest />";
        using HttpRequestMessage request =
            new(HttpMethod.Post, "https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset")
            {
                Content = new StringContent(body, Encoding.UTF8, "application/xml")
            };

        HttpRequestMessage sent = await SendAsync(request, CreateOptions());

        String expected = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(body)));
        Assert.AreEqual(expected, sent.Headers.GetValues("x-amz-content-sha256").Single());
    }

    [TestMethod]
    public async Task SendAsync_AuthorizationHeader_HasExpectedFormat()
    {
        using HttpRequestMessage request = new(HttpMethod.Get,
            "https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset");

        HttpRequestMessage sent = await SendAsync(request, CreateOptions());

        String authorization = sent.Headers.GetValues("Authorization").Single();
        StringAssert.StartsWith(authorization, "AWS4-HMAC-SHA256 ");
        StringAssert.Contains(authorization, $"Credential={AccessKeyId}/20260102/us-east-1/route53/aws4_request");
        StringAssert.Contains(authorization, "SignedHeaders=host;x-amz-content-sha256;x-amz-date,");
    }

    [TestMethod]
    public async Task SendAsync_WithSessionToken_AddsAndSignsTokenHeader()
    {
        using HttpRequestMessage request = new(HttpMethod.Get,
            "https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset");

        HttpRequestMessage sent = await SendAsync(request, CreateOptions("token-value"));

        Assert.AreEqual("token-value", sent.Headers.GetValues("x-amz-security-token").Single());
        StringAssert.Contains(
            sent.Headers.GetValues("Authorization").Single(),
            "SignedHeaders=host;x-amz-content-sha256;x-amz-date;x-amz-security-token,");
    }

    [TestMethod]
    [DataRow("https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset", null)]
    [DataRow("https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset?type=A&name=home.example.com", null)]
    [DataRow("https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset?name=a%20b&maxitems=1", null)]
    [DataRow("https://route53.amazonaws.com/2013-04-01/hostedzone/Z123/rrset?type=A", "token-value")]
    public async Task SendAsync_Signature_MatchesIndependentComputation(String url, String? sessionToken)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, url);

        HttpRequestMessage sent = await SendAsync(request, CreateOptions(sessionToken));

        String amzDate = sent.Headers.GetValues("x-amz-date").Single();
        String expected = ComputeSignature(new Uri(url), "GET", amzDate, sessionToken);
        StringAssert.Contains(sent.Headers.GetValues("Authorization").Single(), $"Signature={expected}");
    }

    [TestMethod]
    public async Task SendAsync_QueryParameterOrder_DoesNotChangeSignature()
    {
        FakeTimeProvider timeProvider = new(FixedUtcNow);
        using HttpRequestMessage first = new(HttpMethod.Get, "https://route53.amazonaws.com/rrset?type=A&name=x");
        using HttpRequestMessage second = new(HttpMethod.Get, "https://route53.amazonaws.com/rrset?name=x&type=A");

        HttpRequestMessage sentFirst = await SendAsync(first, CreateOptions(), timeProvider);
        HttpRequestMessage sentSecond = await SendAsync(second, CreateOptions(), timeProvider);

        Assert.AreEqual(
            sentFirst.Headers.GetValues("Authorization").Single(),
            sentSecond.Headers.GetValues("Authorization").Single());
    }

    [TestMethod]
    public async Task SendAsync_WithoutRequestUri_Throws()
    {
        using HttpRequestMessage request = new(HttpMethod.Get, (Uri?)null);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => SendAsync(request, CreateOptions()));
    }

    [TestMethod]
    public async Task SendAsync_WithRelativeRequestUri_Throws()
    {
        using HttpRequestMessage request = new(HttpMethod.Get,
            new Uri("/2013-04-01/hostedzone/Z123/rrset", UriKind.Relative));

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => SendAsync(request, CreateOptions()));
    }

    // Independent SigV4 implementation used to cross-check the handler
    private static String ComputeSignature(Uri uri, String method, String amzDate, String? sessionToken)
    {
        String dateStamp = amzDate[..8];
        String payloadHash = Convert.ToHexStringLower(SHA256.HashData([]));

        String query = String.Join('&', uri.Query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .Select(pair => (Key: Uri.EscapeDataString(Uri.UnescapeDataString(pair[0])),
                Value: Uri.EscapeDataString(Uri.UnescapeDataString(pair.Length > 1 ? pair[1] : String.Empty))))
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .ThenBy(pair => pair.Value, StringComparer.Ordinal)
            .Select(pair => $"{pair.Key}={pair.Value}"));

        String canonicalHeaders = $"host:{uri.Authority}\nx-amz-content-sha256:{payloadHash}\nx-amz-date:{amzDate}\n";
        String signedHeaders = "host;x-amz-content-sha256;x-amz-date";
        if (sessionToken is not null)
        {
            canonicalHeaders += $"x-amz-security-token:{sessionToken}\n";
            signedHeaders += ";x-amz-security-token";
        }

        String canonicalRequest =
            $"{method}\n{uri.AbsolutePath}\n{query}\n{canonicalHeaders}\n{signedHeaders}\n{payloadHash}";
        String scope = $"{dateStamp}/us-east-1/route53/aws4_request";
        String stringToSign =
            $"AWS4-HMAC-SHA256\n{amzDate}\n{scope}\n{Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequest)))}";

        Byte[] key = Encoding.UTF8.GetBytes("AWS4" + SecretAccessKey);
        foreach (String part in new[] { dateStamp, "us-east-1", "route53", "aws4_request" })
            key = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(part));

        return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(stringToSign)));
    }

    private sealed class CapturingHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Request = request;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    private sealed class StaticOptionsMonitor<T>(T currentValue) : IOptionsMonitor<T>
    {
        public T CurrentValue => currentValue;

        public T Get(String? name)
        {
            return currentValue;
        }

        public IDisposable? OnChange(Action<T, String?> listener)
        {
            return null;
        }
    }
}
