using Mauren.DynamicDns.Infrastructure;
using Mauren.DynamicDns.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
///     Service registration extensions for the Dynamic DNS infrastructure layer.
/// </summary>
public static class InfrastructureExtensions
{
    /// <summary>
    ///     Registers persistence services and the DNS and public IP provider infrastructure selected in <paramref name="configure" />.
    /// </summary>
    /// <param name="services">The service collection to add registrations to.</param>
    /// <param name="configuration">The application configuration used to bind persistence and provider options.</param>
    /// <param name="configure">Callback that selects the DNS and public IP providers.</param>
    /// <returns>The same <paramref name="services" /> instance, for chaining.</returns>
    /// <exception cref="InvalidOperationException">
    ///     No supported <see cref="DnsProvider" /> or <see cref="PublicIpProvider" /> was selected.
    /// </exception>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration, Action<DynamicDnsInfrastructureOptions>? configure)
    {
        // Add Persistence services
        services.AddPersistence(configuration);

        DynamicDnsInfrastructureOptions options = new();
        configure?.Invoke(options);

        // Conditionally register DNS provider infrastructure
        switch (options.DnsProvider)
        {
            case DnsProvider.Route53:
                services.AddRoute53Infrastructure(configuration);
                break;

            default:
                throw new InvalidOperationException($"A {nameof(DnsProvider)} must be specified.");
        }

        // Conditionally register Public IP provider infrastructure
        switch (options.PublicIpProvider)
        {
            case PublicIpProvider.Ipify:
                services.AddIpifyInfrastructure(configuration);
                break;

            default:
                throw new InvalidOperationException($"A {nameof(PublicIpProvider)} must be specified.");
        }

        return services;
    }
}