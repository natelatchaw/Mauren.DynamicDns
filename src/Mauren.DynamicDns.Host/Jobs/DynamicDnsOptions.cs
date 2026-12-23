namespace Mauren.DynamicDns.Host.Jobs;

/// <summary>
///     Settings for the scheduled <see cref="UpdateDnsRecordJob" />.
/// </summary>
public class DynamicDnsOptions
{
    /// <summary>
    ///     The configuration section these options are bound from.
    /// </summary>
    public const String SectionName = "DynamicDns";

    /// <summary>
    ///     The fully qualified name of the DNS record to keep in sync with the host's public IP
    ///     (for example <c>home.example.com</c>).
    /// </summary>
    [Obsolete(message: "Use per-credentials instead", error: true)]
    public String DomainName { get; init; } = String.Empty;

    /// <summary>
    ///     A Quartz cron expression (seconds first) describing how often the record is checked.
    ///     Defaults to every five minutes.
    /// </summary>
    public String Schedule { get; init; } = "0 */5 * * * ?";
}
