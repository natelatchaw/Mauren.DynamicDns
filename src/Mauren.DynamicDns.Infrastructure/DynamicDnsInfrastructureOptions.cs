namespace Mauren.DynamicDns.Infrastructure;

/// <summary>
///     Selects which provider implementations the infrastructure layer registers.
/// </summary>
public sealed class DynamicDnsInfrastructureOptions
{
    /// <summary>
    ///     The service used to discover the host's public IP address.
    /// </summary>
    public PublicIpProvider PublicIpProvider { get; set; }
}

/// <summary>
///     The supported public IP lookup services.
/// </summary>
public enum PublicIpProvider
{
    /// <summary>
    ///     Unset or unknown public IP provider.
    /// </summary>
    Unknown = 0,

    /// <summary>
    ///     The ipify service (<c>api.ipify.org</c>).
    /// </summary>
    Ipify = 1,
}
