using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Entity Framework Core database context for persisting <see cref="Domain" /> and <see cref="ProviderAccount" /> entities.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    ///     The data protection provider used to encrypt and decrypt stored provider credentials.
    /// </summary>
    private readonly IDataProtectionProvider _dataProtectionProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="AppDbContext" /> class.
    /// </summary>
    /// <param name="options">The database context configuration options.</param>
    /// <param name="dataProtectionProvider">The data protection provider used for credential encryption.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options, IDataProtectionProvider dataProtectionProvider) :
        base(options)
    {
        _dataProtectionProvider = dataProtectionProvider;
    }

    /// <summary>
    ///     The set of configured <see cref="Domain" /> entities.
    /// </summary>
    public DbSet<Domain> Domains { get; set; }

    /// <summary>
    ///     The set of configured <see cref="ProviderAccount" /> entities.
    /// </summary>
    public DbSet<ProviderAccount> ProviderAccounts { get; set; }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly, type =>
        {
            // Define types whose configuration will be explicitly applied
            Type[] ignoredTypes = [typeof(ProviderAccountConfiguration)];
            return !ignoredTypes.Contains(type);
        });

        modelBuilder.ApplyConfiguration(new ProviderAccountConfiguration(_dataProtectionProvider));

        base.OnModelCreating(modelBuilder);
    }
}