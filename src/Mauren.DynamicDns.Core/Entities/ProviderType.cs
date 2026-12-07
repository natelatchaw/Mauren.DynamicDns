namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Identifies a supported DNS hosting provider.
/// </summary>
public enum ProviderType
{
    /// <summary>
    ///     Amazon Web Services Route 53.
    /// </summary>
    Route53,

    /// <summary>
    ///     Cloudflare DNS.
    /// </summary>
    Cloudflare
}