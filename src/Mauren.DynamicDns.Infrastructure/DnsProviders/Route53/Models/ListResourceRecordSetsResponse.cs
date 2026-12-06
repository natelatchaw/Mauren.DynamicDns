using System.Xml.Serialization;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Models;

/// <summary>
///     Response body of the Route 53 <c>ListResourceRecordSets</c> action (<c>GET /hostedzone/{id}/rrset</c>).
///     Only the elements this application uses are mapped; other elements (such as <c>IsTruncated</c> and
///     <c>MaxItems</c>) are ignored during deserialization.
/// </summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ListResourceRecordSets.html" />.
/// </remarks>
[XmlRoot("ListResourceRecordSetsResponse", Namespace = Route53Xml.Namespace)]
public sealed class ListResourceRecordSetsResponse
{
    /// <summary>
    ///     The record sets in the hosted zone, starting at the requested name and type, in Route 53's sort order.
    ///     This is a starting point rather than an exact-match filter, so callers must check each entry's
    ///     <see cref="ResourceRecordSet.Name" /> and <see cref="ResourceRecordSet.Type" />.
    /// </summary>
    [XmlArray("ResourceRecordSets", Namespace = Route53Xml.Namespace)]
    [XmlArrayItem("ResourceRecordSet", Namespace = Route53Xml.Namespace)]
    public List<ResourceRecordSet> ResourceRecordSets { get; set; } = [];
}

/// <summary>
///     A group of DNS records that share the same name and type (for example, all <c>A</c> records for
///     <c>home.example.com.</c>). Used in both list responses and change requests.
/// </summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ResourceRecordSet.html" />.
/// </remarks>
public sealed class ResourceRecordSet
{
    /// <summary>
    ///     The fully qualified domain name. Route 53 returns it with a trailing dot (<c>home.example.com.</c>);
    ///     the trailing dot is optional when sending a request.
    /// </summary>
    [XmlElement("Name", Namespace = Route53Xml.Namespace)]
    public String Name { get; set; } = String.Empty;

    /// <summary>The DNS record type, such as <c>A</c> (IPv4) or <c>AAAA</c> (IPv6).</summary>
    [XmlElement("Type", Namespace = Route53Xml.Namespace)]
    public String Type { get; set; } = String.Empty;

    /// <summary>How long, in seconds, resolvers may cache this record set.</summary>
    [XmlElement("TTL", Namespace = Route53Xml.Namespace)]
    public Int32 Ttl { get; set; }

    /// <summary>The records in the set. For <c>A</c> and <c>AAAA</c> sets each value is an IP address.</summary>
    [XmlArray("ResourceRecords", Namespace = Route53Xml.Namespace)]
    [XmlArrayItem("ResourceRecord", Namespace = Route53Xml.Namespace)]
    public List<ResourceRecord> ResourceRecords { get; set; } = [];
}

/// <summary>A single DNS record value within a <see cref="ResourceRecordSet" />.</summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ResourceRecord.html" />.
/// </remarks>
public sealed class ResourceRecord
{
    /// <summary>The record data, such as <c>203.0.113.10</c> for an <c>A</c> record.</summary>
    [XmlElement("Value", Namespace = Route53Xml.Namespace)]
    public String Value { get; set; } = String.Empty;
}