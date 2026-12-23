using System.Xml.Serialization;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Models;

/// <summary>Response body of the Route 53 <c>ChangeResourceRecordSets</c> action.</summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ChangeResourceRecordSets.html" />.
/// </remarks>
[XmlRoot("ChangeResourceRecordSetsResponse", Namespace = Route53Xml.Namespace)]
public sealed class ChangeResourceRecordSetsResponse
{
    /// <summary>Describes the submitted change and its propagation status.</summary>
    [XmlElement("ChangeInfo", Namespace = Route53Xml.Namespace)]
    public ChangeInfo ChangeInfo { get; set; } = new();
}

/// <summary>The identifier, status and submission time of a submitted change.</summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ChangeInfo.html" />.
/// </remarks>
public sealed class ChangeInfo
{
    /// <summary>The change identifier (for example <c>/change/C2682N5HXP0BZ4</c>), usable with <c>GetChange</c>.</summary>
    [XmlElement("Id", Namespace = Route53Xml.Namespace)]
    public String Id { get; set; } = String.Empty;

    /// <summary>
    ///     <c>PENDING</c> while the change propagates to Route 53's DNS servers, then <c>INSYNC</c>.
    ///     A <c>PENDING</c> status on a fresh response means the change was accepted.
    /// </summary>
    [XmlElement("Status", Namespace = Route53Xml.Namespace)]
    public String Status { get; set; } = String.Empty;

    /// <summary>When Route 53 received the change, as deserialized (the <see cref="DateTime.Kind" /> is local).</summary>
    [XmlElement("SubmittedAt", Namespace = Route53Xml.Namespace)]
    public DateTime SubmittedAt { get; set; }

    /// <summary>The <see cref="SubmittedAt" /> value converted to UTC. Not part of the XML.</summary>
    [XmlIgnore]
    public DateTime SubmittedAtUtc => SubmittedAt.ToUniversalTime();
}