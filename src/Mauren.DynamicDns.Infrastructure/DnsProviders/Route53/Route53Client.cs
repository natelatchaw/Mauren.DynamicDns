using Mauren.Api.Client;
using Microsoft.Extensions.Logging;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;

/// <summary>
///     XML API client for the Route 53 REST API. Requests are signed by <see cref="AwsSigV4Handler" />.
/// </summary>
[ConfigurationSection("DnsProviders:Route53")]
public class Route53Client(HttpClient httpClient, ILogger<Route53Client> logger) : XmlApiClient(httpClient)
{
    private ILogger<Route53Client> _logger = logger;
}