using System.ComponentModel.DataAnnotations;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;

/// <summary>
///     Settings for the Route 53 DNS provider, validated on application start.
/// </summary>
public sealed class Route53Options
{
    /// <summary>
    ///     The configuration section these options are bound from.
    /// </summary>
    public const String SectionName = "DnsProviders:Route53";

    /// <summary>
    ///     The Route 53 hosted zone ID that contains the record to update (e.g. <c>Z0123456789ABCDEFGHIJ</c>).
    /// </summary>
    //[Required]
    [Obsolete(message: "Use per-request credentials instead", error: true)]
    public String ZoneId { get; init; } = String.Empty;

    /// <summary>
    ///     The TTL, in seconds, applied to records written by an UPSERT.
    /// </summary>
    [Range(1, Int32.MaxValue)]
    public Int32 Ttl { get; init; } = 300;
}
