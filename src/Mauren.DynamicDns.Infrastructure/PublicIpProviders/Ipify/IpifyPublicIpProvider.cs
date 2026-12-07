using System.Net;
using Mauren.Api.Client;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify.Endpoints;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;

/// <summary>
///     An <see cref="IPublicIpProvider" /> that discovers the host's public IP address using ipify.
/// </summary>
public class IpifyPublicIpProvider : IPublicIpProvider
{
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
    public IpifyPublicIpProvider(ILogger<IpifyPublicIpProvider> logger, IpifyClient client,
        IOptions<IpifyOptions> options)
    {
        _logger = logger;
        _client = client;
        _options = options;
    }

    /// <inheritdoc />
    /// <exception cref="Exception">ipify returned a missing or unparseable IP address.</exception>
    public async Task<IPAddress> GetPublicIpAsync(CancellationToken cancellationToken = default)
    {
        String format = _options.Value.Format;
        IEndpoint endpoint = new IpifyEndpoint().Format(format);
        IpifyResponse? response = await _client
            .SendAsync<IpifyResponse>(HttpMethod.Get, endpoint, cancellationToken: cancellationToken);
        return IPAddress.TryParse(response?.Ip, out IPAddress? address)
            ? address
            : throw new Exception("No IP address received");
    }
}