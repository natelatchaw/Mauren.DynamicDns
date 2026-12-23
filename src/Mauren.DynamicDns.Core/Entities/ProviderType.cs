namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Identifies a supported DNS hosting provider.
/// </summary>
public enum ProviderType
{
    /// <summary>
    ///     Default uninitialized or unknown provider.
    /// </summary>
    Unknown = 0,

    /// <summary>
    ///     Amazon Web Services Route 53.
    /// </summary>
    Route53,

    /// <summary>
    ///     Cloudflare DNS.
    /// </summary>
    Cloudflare
}
