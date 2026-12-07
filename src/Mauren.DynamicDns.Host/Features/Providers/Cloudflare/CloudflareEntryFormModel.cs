using System.ComponentModel.DataAnnotations;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Host.Features.Providers.Cloudflare;

/// <summary>
///     Form model for capturing Cloudflare account credentials.
/// </summary>
public sealed class CloudflareAccountFormModel : ProviderAccountFormModel
{
    /// <summary>
    ///     The Cloudflare API token used to authenticate DNS update requests.
    /// </summary>
    [Required]
    public String ApiToken { get; set; } = String.Empty;

    /// <inheritdoc />
    public override ProviderCredential ToCredential() => new CloudflareCredential(ApiToken);
}