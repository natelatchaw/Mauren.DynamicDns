using Mauren.DynamicDns.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Dependency injection and startup initialization extensions for the persistence layer.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registers <see cref="AppDbContext" /> configured for SQLite along with persistence repositories.
    /// </summary>
    /// <param name="services">The service collection to add persistence services to.</param>
    /// <param name="configuration">The application configuration providing the <c>DefaultConnection</c> connection string.</param>
    /// <returns>The same <paramref name="services" /> instance, for chaining.</returns>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Add DbContext
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"),
                builder => { builder.MigrationsAssembly(typeof(AppDbContext).Assembly); });
        });

        // Add Repositories
        services.AddRepositories();

        return services;
    }

    /// <summary>
    ///     Ensures the backing SQLite database directory exists and applies pending migrations using a scoped
    ///     <see cref="AppDbContext" />.
    /// </summary>
    /// <param name="serviceProvider">The root service provider used to create an initialization scope.</param>
    /// <param name="cancellationToken">A token used to cancel database initialization.</param>
    /// <returns>A task that completes when database initialization finishes.</returns>
    public static async Task InitializePersistenceAsync(this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (dbContext.Database.GetDbConnection() is SqliteConnection sqliteConnection
            && !String.IsNullOrWhiteSpace(sqliteConnection.DataSource)
            && !String.Equals(sqliteConnection.DataSource, ":memory:", StringComparison.OrdinalIgnoreCase)
            && !sqliteConnection.DataSource.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
        {
            String? directory = Path.GetDirectoryName(Path.GetFullPath(sqliteConnection.DataSource));
            if (!String.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
        }

        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}