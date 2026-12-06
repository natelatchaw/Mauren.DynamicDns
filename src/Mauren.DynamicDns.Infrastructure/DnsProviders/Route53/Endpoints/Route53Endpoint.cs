using Mauren.Api.Client;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Endpoints;

/// <summary>
///     The root of the Route 53 REST API. The base address (including the API version) comes from configuration.
/// </summary>
/// <seealso href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_Operations.html" />
public class Route53Endpoint : Endpoint<Route53Endpoint>
{
    /// <summary>
    ///     Targets a hosted zone: <c>/hostedzone/{zoneId}</c>.
    /// </summary>
    /// <param name="zoneId">The hosted zone ID.</param>
    /// <returns>The hosted zone endpoint.</returns>
    public HostedZoneEndpoint<Route53Endpoint> HostedZone(String zoneId)
    {
        return new HostedZoneEndpoint<Route53Endpoint>(this, zoneId);
    }
}