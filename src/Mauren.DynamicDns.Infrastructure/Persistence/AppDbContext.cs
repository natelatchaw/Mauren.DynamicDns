using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Entity Framework Core database context for persisting <see cref="DomainEntity" /> and
///     <see cref="ProviderAccountEntity" /> records.
/// </summary>
internal class AppDbContext : DbContext
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="AppDbContext" /> class.
    /// </summary>
    /// <param name="options">The database context configuration options.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    ///     The set of persisted <see cref="DomainEntity" /> records.
    /// </summary>
    public DbSet<DomainEntity> Domains => Set<DomainEntity>();

    /// <summary>
    ///     The set of persisted <see cref="ProviderAccountEntity" /> records.
    /// </summary>
    public DbSet<ProviderAccountEntity> ProviderAccounts => Set<ProviderAccountEntity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}