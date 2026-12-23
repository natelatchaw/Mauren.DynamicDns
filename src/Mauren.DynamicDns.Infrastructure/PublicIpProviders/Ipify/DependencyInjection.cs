using Mauren.Api.Client.Authentication;
using Mauren.DynamicDns.Core;
using Mauren.DynamicDns.Infrastructure.PublicIpProviders.Ipify;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
///     Service registration extensions for the ipify public IP provider.
/// </summary>
public static class IpifyInfrastructureExtensions
{
    /// <summary>
    ///     Registers the ipify options, API client, and the <see cref="IpifyPublicIpProvider" />
    ///     implementation of <see cref="IPublicIpProvider" />.
    /// </summary>
    /// <param name="services">The service collection to add registrations to.</param>
    /// <param name="configuration">
    ///     The application configuration. Settings are bound from the <see cref="IpifyOptions.SectionName" /> section.
    /// </param>
    /// <returns>The same <paramref name="services" /> instance, for chaining.</returns>
    public static IServiceCollection AddIpifyInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add ipify options and validate on start
        services.AddOptions<IpifyOptions>()
            .Bind(configuration.GetRequiredSection(IpifyOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Add ipify client
        services.AddApiClient<IpifyClient, EmptyCredential, EmptyAuthenticationState>(configuration);

        // Add Memory Cache
        services.AddMemoryCache();

        // Add Ipify Public IP provider service
        services.AddTransient<IPublicIpProvider, IpifyPublicIpProvider>();

        return services;
    }
}
