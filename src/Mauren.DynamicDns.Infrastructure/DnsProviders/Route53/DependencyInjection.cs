using Mauren.Api.Client.Authentication;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Infrastructure;
using Mauren.DynamicDns.Infrastructure.DnsProviders.Route53;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
///     Service registration extensions for the AWS Route 53 DNS provider.
/// </summary>
public static class Route53InfrastructureExtensions
{
    /// <summary>
    ///     Registers the Route 53 options, the SigV4 signing handler, <see cref="TimeProvider.System" />, the Route 53 API client,
    ///     and the <see cref="Route53DnsProvider" /> implementation of <see cref="IDnsProvider" />
    ///     (both unkeyed and keyed under <see cref="DnsProvider.Route53" />).
    /// </summary>
    /// <param name="services">The service collection to add registrations to.</param>
    /// <param name="configuration">
    ///     The application configuration. Route 53 settings are bound from the
    ///     <see cref="Route53Options.SectionName" /> section and signing settings from
    ///     <see cref="AwsSigV4Options.SectionName" />.
    /// </param>
    /// <returns>The same <paramref name="services" /> instance, for chaining.</returns>
    /// <remarks>
    ///     <see cref="Route53Options" /> is validated on application start, so a missing zone ID fails fast.
    /// </remarks>
    public static IServiceCollection AddRoute53Infrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add Route53 zone options and validate on start
        services.AddOptions<Route53Options>()
            .Bind(configuration.GetRequiredSection(Route53Options.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Add AWS SigV4 options and bind to configuration
        services.AddOptions<AwsSigV4Options>().Bind(configuration.GetSection(AwsSigV4Options.SectionName));
        // Add AWS SigV4 HTTP delegating handler
        services.AddTransient<AwsSigV4Handler>();

        // Add Route53 client
        services.AddApiClient<Route53Client, EmptyCredential, EmptyAuthenticationState>(configuration)
            .AddHttpMessageHandler<AwsSigV4Handler>();

        // Add Time Provider
        services.TryAddSingleton(TimeProvider.System);

        // Add Route53 DNS provider service
        services.AddTransient<IDnsProvider, Route53DnsProvider>();
        services.AddKeyedTransient<IDnsProvider, Route53DnsProvider>(DnsProvider.Route53);

        return services;
    }
}