namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53.Models;

/// <summary>Shared XML constants for the Route 53 REST API models.</summary>
internal static class Route53Xml
{
    /// <summary>
    ///     The XML namespace of every Route 53 request and response element (API version <c>2013-04-01</c>).
    ///     Route 53 rejects request bodies that omit it, and <see cref="System.Xml.Serialization.XmlSerializer" />
    ///     will not match response elements without it.
    /// </summary>
    public const String Namespace = "https://route53.amazonaws.com/doc/2013-04-01/";
}