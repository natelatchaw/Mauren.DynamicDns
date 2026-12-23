using System.ComponentModel.DataAnnotations;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Host.Features.Providers.Route53;

/// <summary>
///     Form model for capturing AWS Route 53 account credentials.
/// </summary>
public sealed class Route53AccountFormModel : ProviderAccountFormModel
{
    /// <summary>
    ///     The AWS IAM access key ID.
    /// </summary>
    [Required]
    public String AccessKeyId { get; set; } = String.Empty;

    /// <summary>
    ///     The AWS IAM secret access key.
    /// </summary>
    [Required]
    public String SecretAccessKey { get; set; } = String.Empty;

    /// <inheritdoc />
    public override ProviderCredential ToCredential() => new Route53Credential(AccessKeyId, SecretAccessKey);
}