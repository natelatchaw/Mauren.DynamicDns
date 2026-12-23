using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Infrastructure.Persistence.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Repositories;

/// <summary>
///     Dependency injection extension methods for registering persistence repositories.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registers all Entity Framework Core repository implementations in the provided <paramref name="services" />.
    /// </summary>
    /// <param name="services">The service collection to register repositories into.</param>
    /// <returns>The same <paramref name="services" /> instance, for chaining.</returns>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // Add ProviderAccount repository
        services.AddScoped<IProviderAccountRepository, ProviderAccountRepository>();
        services.AddScoped<IProviderAccountQueries, ProviderAccountQueries>();

        // Add Domain repository
        services.AddScoped<IDomainRepository, DomainRepository>();
        services.AddScoped<IDomainQueries, DomainQueries>();

        // Add Schedule repository
        services.AddScoped<IScheduleRepository, ScheduleRepository>();
        services.AddScoped<IScheduleQueries, ScheduleQueries>();

        return services;
    }
}
