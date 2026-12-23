using Mauren.Api.Client;
using Microsoft.Extensions.Logging;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;

/// <summary>
///     XML API client for the Route 53 REST API. Requests are signed by <see cref="AwsSigV4Handler" />.
/// </summary>
/// <param name="httpClient">The <see cref="HttpClient" /> configured for Route 53 requests.</param>
/// <param name="logger">The logger injected for client diagnostics.</param>
[ConfigurationSection("DnsProviders:Route53")]
public class Route53Client(HttpClient httpClient, ILogger<Route53Client> logger) : XmlApiClient(httpClient)
{
    /// <summary>
    ///     The logger injected for client diagnostics.
    /// </summary>
    private ILogger<Route53Client> _logger = logger;
}