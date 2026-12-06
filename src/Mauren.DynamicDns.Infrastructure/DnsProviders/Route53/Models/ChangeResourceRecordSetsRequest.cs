using System.Xml.Serialization;

namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Models;

/// <summary>
///     Request body of the Route 53 <c>ChangeResourceRecordSets</c> action (<c>POST /hostedzone/{id}/rrset</c>),
///     which creates, replaces or deletes record sets.
/// </summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ChangeResourceRecordSets.html" />.
/// </remarks>
[XmlRoot("ChangeResourceRecordSetsRequest", Namespace = Route53Xml.Namespace)]
public sealed class ChangeResourceRecordSetsRequest
{
    /// <summary>The set of changes to apply.</summary>
    [XmlElement("ChangeBatch", Namespace = Route53Xml.Namespace)]
    public ChangeBatch ChangeBatch { get; set; } = new();
}

/// <summary>A group of changes that Route 53 applies together as a single atomic operation.</summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_ChangeBatch.html" />.
/// </remarks>
public sealed class ChangeBatch
{
    /// <summary>The changes in the batch. Route 53 applies all of them or none of them.</summary>
    [XmlArray("Changes", Namespace = Route53Xml.Namespace)]
    [XmlArrayItem("Change", Namespace = Route53Xml.Namespace)]
    public List<Change> Changes { get; set; } = [];
}

/// <summary>A single action applied to one <see cref="Models.ResourceRecordSet" />.</summary>
/// <remarks>
///     See <see href="https://docs.aws.amazon.com/Route53/latest/APIReference/API_Change.html" />.
/// </remarks>
public sealed class Change
{
    /// <summary>
    ///     The action to perform: <c>CREATE</c> (fails if the set exists), <c>DELETE</c> (the values must match
    ///     exactly), or <c>UPSERT</c> (create the set, or replace it if it already exists). Defaults to
    ///     <c>UPSERT</c>, which suits dynamic DNS.
    /// </summary>
    [XmlElement("Action", Namespace = Route53Xml.Namespace)]
    public String Action { get; set; } = "UPSERT";

    /// <summary>The record set to create, replace or delete.</summary>
    [XmlElement("ResourceRecordSet", Namespace = Route53Xml.Namespace)]
    public ResourceRecordSet ResourceRecordSet { get; set; } = new();
}