namespace Mauren.DynamicDns.Infrastructure;

/// <summary>
///     Selects which provider implementations the infrastructure layer registers.
/// </summary>
public sealed class DynamicDnsInfrastructureOptions
{
    /// <summary>
    ///     The DNS provider used to read and update the record.
    /// </summary>
    public DnsProvider DnsProvider { get; set; }

    /// <summary>
    ///     The service used to discover the host's public IP address.
    /// </summary>
    public PublicIpProvider PublicIpProvider { get; set; }
}

/// <summary>
///     The supported DNS providers.
/// </summary>
public enum DnsProvider
{
    /// <summary>
    ///     AWS Route 53, accessed through its REST API.
    /// </summary>
    Route53
}

/// <summary>
///     The supported public IP lookup services.
/// </summary>
public enum PublicIpProvider
{
    /// <summary>
    ///     The ipify service (<c>api.ipify.org</c>).
    /// </summary>
    Ipify
}