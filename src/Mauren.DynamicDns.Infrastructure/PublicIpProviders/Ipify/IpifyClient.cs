using Mauren.Api.Client;
using Microsoft.Extensions.Logging;

namespace Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;

/// <summary>
///     JSON API client for the ipify public IP lookup service.
/// </summary>
[ConfigurationSection("PublicIpProviders:Ipify")]
public class IpifyClient : JsonApiClient
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="IpifyClient" /> class.
    /// </summary>
    /// <param name="logger">The logger used for diagnostics.</param>
    /// <param name="httpClient">The configured HTTP client.</param>
    public IpifyClient(ILogger<IpifyClient> logger, HttpClient httpClient) : base(httpClient)
    {
    }
}