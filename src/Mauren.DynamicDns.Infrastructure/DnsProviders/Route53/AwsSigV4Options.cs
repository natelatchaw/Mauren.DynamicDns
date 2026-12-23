namespace Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;

/// <summary>
///     Credentials and scope used by <see cref="AwsSigV4Handler" /> to sign requests.
/// </summary>
public sealed class AwsSigV4Options
{
    /// <summary>
    ///     The configuration section these options are bound from.
    /// </summary>
    public const String SectionName = "DnsProviders:Route53";

    /// <summary>
    ///     The AWS access key ID.
    /// </summary>
    //[Required]
    [Obsolete(message: "Use per-request credentials instead", error: true)]
    public String AccessKeyId { get; init; } = String.Empty;

    /// <summary>
    ///     The AWS secret access key used to derive the signing key.
    /// </summary>
    //[Required]
    [Obsolete(message: "Use per-request credentials instead", error: true)]
    public String SecretAccessKey { get; init; } = String.Empty;

    /// <summary>
    ///     The session token for temporary credentials, or <see langword="null" /> for long-term credentials.
    /// </summary>
    public String? SessionToken { get; init; }

    /// <summary>
    ///     The region to sign for. Route 53 is a global service and always signs as <c>us-east-1</c>.
    /// </summary>
    public String Region { get; init; } = "us-east-1";

    /// <summary>
    ///     The AWS service name in the credential scope.
    /// </summary>
    public String Service { get; init; } = "route53";
}
