using System.Net;
using Mauren.Api.Client;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify.Endpoints;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;

/// <summary>
///     An <see cref="IPublicIpProvider" /> that discovers the host's public IP address using ipify.
/// </summary>
public class IpifyPublicIpProvider : IPublicIpProvider
{
    /// <summary>
    ///     The memory cache key used to store the resolved public IP address.
    /// </summary>
    private const String CacheKey = "Ipify:PublicIp";

    /// <summary>
    ///     The semaphore used to synchronize concurrent cache population across calls.
    /// </summary>
    private static readonly SemaphoreSlim CacheLock = new(1, 1);

    /// <summary>
    ///     The memory cache used to store the resolved public IP address between calls.
    /// </summary>
    private readonly IMemoryCache _cache;

    /// <summary>
    ///     The ipify REST API client used to query the current public IP address.
    /// </summary>
    private readonly IpifyClient _client;

    /// <summary>
    ///     The logger injected for provider diagnostics.
    /// </summary>
    private readonly ILogger<IpifyPublicIpProvider> _logger;

    /// <summary>
    ///     The ipify options specifying the response format.
    /// </summary>
    private readonly IOptions<IpifyOptions> _options;

    /// <summary>
    ///     Initializes a new instance of the <see cref="IpifyPublicIpProvider" /> class.
    /// </summary>
    /// <param name="logger">The logger injected for diagnostics.</param>
    /// <param name="client">The ipify API client.</param>
    /// <param name="options">The ipify settings.</param>
    /// <param name="cache">The memory cache used to store the resolved public IP address.</param>
    public IpifyPublicIpProvider(ILogger<IpifyPublicIpProvider> logger, IpifyClient client,
        IOptions<IpifyOptions> options, IMemoryCache cache)
    {
        _logger = logger;
        _client = client;
        _options = options;
        _cache = cache;
    }

    /// <inheritdoc />
    /// <exception cref="Exception">ipify returned a missing or unparseable IP address.</exception>
    public async Task<IPAddress> GetPublicIpAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out IPAddress? cachedAddress) && cachedAddress is not null)
        {
            return cachedAddress;
        }

        await CacheLock.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            if (_cache.TryGetValue(CacheKey, out cachedAddress) && cachedAddress is not null)
            {
                return cachedAddress;
            }

            String format = _options.Value.Format;
            IEndpoint endpoint = new IpifyEndpoint().Format(format);
            IpifyResponse? response = await _client
                .SendAsync<IpifyResponse>(HttpMethod.Get, endpoint, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
            IPAddress address = IPAddress.TryParse(response?.Ip, out IPAddress? parsedAddress)
                ? parsedAddress
                : throw new Exception("No IP address received");

            _cache.Set(CacheKey, address, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _options.Value.CacheDuration,
            });

            return address;
        }
        finally
        {
            CacheLock.Release();
        }
    }
}
