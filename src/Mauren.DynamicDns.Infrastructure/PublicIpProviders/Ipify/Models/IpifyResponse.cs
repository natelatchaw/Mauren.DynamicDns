using System.Text.Json.Serialization;

namespace Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify.Models;

/// <summary>
///     The JSON body returned by ipify, for example <c>{"ip":"203.0.113.10"}</c>.
/// </summary>
public sealed class IpifyResponse
{
    /// <summary>
    ///     The caller's public IP address as text.
    /// </summary>
    [JsonPropertyName("ip")]
    public String Ip { get; set; } = String.Empty;
}