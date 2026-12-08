using System.Text;
using System.Text.Json.Serialization;
using Mauren.DynamicDns.Core.Compliance;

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
public sealed record Route53Credential : ProviderCredential
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Route53Credential" /> class.
    /// </summary>
    /// <param name="accessKeyId">The AWS IAM access key ID.</param>
    /// <param name="secretAccessKey">The AWS IAM secret access key.</param>
    /// <exception cref="ArgumentException">
    ///     <paramref name="accessKeyId" /> or <paramref name="secretAccessKey" /> is <see langword="null" />, empty, or
    ///     whitespace.
    /// </exception>
    public Route53Credential(String accessKeyId, String secretAccessKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessKeyId);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretAccessKey);

        AccessKeyId = accessKeyId;
        SecretAccessKey = secretAccessKey;
    }

    /// <summary>
    ///     Gets the AWS IAM access key ID.
    /// </summary>
    public String AccessKeyId { get; }

    /// <summary>
    ///     Gets the AWS IAM secret access key.
    /// </summary>
    [SecretData]
    public String SecretAccessKey { get; }

    /// <inheritdoc />
    public override ProviderType ProviderType => ProviderType.Route53;

    /// <summary>
    ///     Deconstructs this credential into its access key ID and secret access key components.
    /// </summary>
    /// <param name="accessKeyId">Receives the AWS IAM access key ID.</param>
    /// <param name="secretAccessKey">Receives the AWS IAM secret access key.</param>
    public void Deconstruct(out String accessKeyId, out String secretAccessKey)
    {
        accessKeyId = AccessKeyId;
        secretAccessKey = SecretAccessKey;
    }

    /// <inheritdoc />
    protected override Boolean PrintMembers(StringBuilder builder)
    {
        builder.Append($"{nameof(ProviderType)} = {ProviderType}, ");
        builder.Append($"{nameof(AccessKeyId)} = {AccessKeyId}, ");
        builder.Append($"{nameof(SecretAccessKey)} = [REDACTED]");
        return true;
    }
}

/// <summary>
///     Authentication credentials for a Cloudflare provider account.
/// </summary>
public sealed record CloudflareCredential : ProviderCredential
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CloudflareCredential" /> class.
    /// </summary>
    /// <param name="apiKey">The Cloudflare API token or key used to authenticate requests.</param>
    /// <exception cref="ArgumentException"><paramref name="apiKey" /> is <see langword="null" />, empty, or whitespace.</exception>
    public CloudflareCredential(String apiKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        ApiKey = apiKey;
    }

    /// <summary>
    ///     Gets the Cloudflare API token or key used to authenticate requests.
    /// </summary>
    [SecretData]
    public String ApiKey { get; }

    /// <inheritdoc />
    public override ProviderType ProviderType => ProviderType.Cloudflare;

    /// <summary>
    ///     Deconstructs this credential into its API key component.
    /// </summary>
    /// <param name="apiKey">Receives the Cloudflare API token or key.</param>
    public void Deconstruct(out String apiKey)
    {
        apiKey = ApiKey;
    }

    /// <inheritdoc />
    protected override Boolean PrintMembers(StringBuilder builder)
    {
        builder.Append($"{nameof(ProviderType)} = {ProviderType}, ");
        builder.Append($"{nameof(ApiKey)} = [REDACTED]");
        return true;
    }
}