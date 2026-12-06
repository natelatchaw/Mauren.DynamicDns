namespace Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;

/// <summary>
///     Settings for the ipify public IP provider.
/// </summary>
public sealed class IpifyOptions
{
    /// <summary>
    ///     The configuration section these options are bound from.
    /// </summary>
    public const String SectionName = "PublicIpProviders:Ipify";

    /// <summary>
    ///     The response format requested from ipify. Defaults to <c>json</c>, the only format the client can parse.
    /// </summary>
    public String Format { get; init; } = "json";
}