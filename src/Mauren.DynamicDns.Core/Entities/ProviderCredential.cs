using System.Text.Json.Serialization;

namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Base record for provider-specific authentication credentials serialized polymorphically as JSON.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Route53Credential), "route53")]
[JsonDerivedType(typeof(CloudflareCredential), "cloudflare")]
public abstract record ProviderCredential
{
    /// <summary>
    ///     Gets the <see cref="Entities.ProviderType" /> corresponding to this credential record.
    /// </summary>
    [JsonIgnore]
    public abstract ProviderType ProviderType { get; }
}

/// <summary>
///     Authentication credentials for an AWS Route 53 provider account.
/// </summary>
/// <param name="AccessKeyId">The AWS IAM access key ID.</param>
/// <param name="SecretAccessKey">The AWS IAM secret access key.</param>
public sealed record Route53Credential(String AccessKeyId, String SecretAccessKey) : ProviderCredential
{
    /// <inheritdoc />
    public override ProviderType ProviderType => ProviderType.Route53;
}

/// <summary>
///     Authentication credentials for a Cloudflare provider account.
/// </summary>
/// <param name="ApiKey">The Cloudflare API token or key used to authenticate requests.</param>
public sealed record CloudflareCredential(String ApiKey) : ProviderCredential
{
    /// <inheritdoc />
    public override ProviderType ProviderType => ProviderType.Cloudflare;
}