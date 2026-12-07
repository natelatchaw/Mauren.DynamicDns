namespace Mauren.DynamicDns.Host.Shims;

/// <summary>
///     Maps short, container-friendly environment variables (for example <c>ROUTE53__ZONE_ID</c>) onto the
///     application's regular configuration keys (for example <c>DnsProviders:Route53:ZoneId</c>).
/// </summary>
/// <remarks>
///     The shim only adds a configuration source. Options classes and <see cref="IConfiguration" /> consumers are
///     unaffected and keep reading the full hierarchical keys. Because the source is added last, a variable that is
///     set overrides <c>appsettings.json</c>, user-secrets, the standard environment variables and the command line.
///     A variable that is unset or empty contributes nothing, so the value from the other sources is kept.
/// </remarks>
public static class ShortEnvironmentVariablesExtensions
{
    /// <summary>
    ///     The map from short environment variable names to their target hierarchical configuration keys.
    /// </summary>
    private static readonly IReadOnlyDictionary<String, String> Mappings = new Dictionary<String, String>
    {
        ["DOMAIN_NAME"] = "DynamicDns:DomainName",
        ["SCHEDULE"] = "DynamicDns:Schedule",

        ["ROUTE53__BASE_ADDRESS"] = "DnsProviders:Route53:BaseAddress",
        ["ROUTE53__ZONE_ID"] = "DnsProviders:Route53:ZoneId",
        ["ROUTE53__TTL"] = "DnsProviders:Route53:Ttl",
        ["ROUTE53__ACCESS_KEY_ID"] = "DnsProviders:Route53:AccessKeyId",
        ["ROUTE53__SECRET_ACCESS_KEY"] = "DnsProviders:Route53:SecretAccessKey",
        ["ROUTE53__SESSION_TOKEN"] = "DnsProviders:Route53:SessionToken",
        ["ROUTE53__REGION"] = "DnsProviders:Route53:Region",
        ["ROUTE53__SERVICE"] = "DnsProviders:Route53:Service",

        ["IPIFY__BASE_ADDRESS"] = "PublicIpProviders:Ipify:BaseAddress",
        ["IPIFY__FORMAT"] = "PublicIpProviders:Ipify:Format"
    };

    /// <summary>
    ///     Adds the short environment variable names as a configuration source that overrides all earlier sources.
    /// </summary>
    /// <param name="configuration">The configuration builder to add the source to.</param>
    /// <returns>The same <paramref name="configuration" />, for chaining.</returns>
    public static IConfigurationBuilder AddShortEnvironmentVariables(this IConfigurationBuilder configuration)
    {
        return configuration.Add(new ShortEnvironmentVariablesSource());
    }

    /// <summary>
    ///     An <see cref="IConfigurationSource" /> that creates a <see cref="ShortEnvironmentVariablesProvider" />.
    /// </summary>
    private sealed class ShortEnvironmentVariablesSource : IConfigurationSource
    {
        /// <inheritdoc />
        public IConfigurationProvider Build(IConfigurationBuilder builder)
        {
            return new ShortEnvironmentVariablesProvider();
        }
    }

    /// <summary>
    ///     A <see cref="ConfigurationProvider" /> that populates configuration keys from short environment variables.
    /// </summary>
    private sealed class ShortEnvironmentVariablesProvider : ConfigurationProvider
    {
        /// <inheritdoc />
        public override void Load()
        {
            Dictionary<String, String?> data = new(StringComparer.OrdinalIgnoreCase);

            foreach ((String variable, String key) in Mappings)
            {
                String? value = Environment.GetEnvironmentVariable(variable);
                if (!String.IsNullOrEmpty(value)) data[key] = value;
            }

            Data = data;
        }
    }
}