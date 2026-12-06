using Mauren.Api.Client;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Endpoints;

/// <summary>
///     A Route 53 hosted zone: <c>/hostedzone/{zoneId}</c>.
/// </summary>
/// <typeparam name="TParentEndpoint">The type of the parent endpoint.</typeparam>
public class HostedZoneEndpoint<TParentEndpoint> : Endpoint<HostedZoneEndpoint<TParentEndpoint>>
    where TParentEndpoint : IEndpoint
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="HostedZoneEndpoint{TParentEndpoint}" /> class.
    /// </summary>
    /// <param name="parent">The parent endpoint.</param>
    /// <param name="zoneId">The hosted zone ID.</param>
    public HostedZoneEndpoint(TParentEndpoint parent, String zoneId) : base(parent, "hostedzone")
    {
        AddPathSegment(zoneId);
    }

    /// <summary>
    ///     Targets the zone's resource record sets: <c>/hostedzone/{zoneId}/rrset</c>.
    /// </summary>
    /// <returns>The record set endpoint.</returns>
    public RecordSetEndpoint<HostedZoneEndpoint<TParentEndpoint>> RecordSets()
    {
        return new RecordSetEndpoint<HostedZoneEndpoint<TParentEndpoint>>(this);
    }
}