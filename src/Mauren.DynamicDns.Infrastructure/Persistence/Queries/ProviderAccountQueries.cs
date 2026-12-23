using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Providers;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Queries;

/// <summary>
///     Entity Framework Core implementation of <see cref="IProviderAccountQueries" /> backed by <see cref="AppDbContext" />.
/// </summary>
internal sealed class ProviderAccountQueries : IProviderAccountQueries
{
    /// <summary>
    ///     The database context used to query provider account projections.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccountQueries" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query provider account projections.</param>
    public ProviderAccountQueries(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    async Task<IReadOnlyCollection<ProviderAccountSummary>> IProviderAccountQueries.GetSummariesAsync(
        CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountSummary> query = _dbContext.ProviderAccounts
            .AsNoTracking()
            .OrderBy(providerAccount => providerAccount.Name)
            .Select(providerAccount =>
                new ProviderAccountSummary(providerAccount.Id, providerAccount.Name, providerAccount.ProviderType));
        return await query
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<ProviderAccountSummary?> IProviderAccountQueries.GetSummaryAsync(Guid id,
        CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountSummary> query = _dbContext.ProviderAccounts
            .AsNoTracking()
            .Where(providerAccount => providerAccount.Id == id)
            .Select(providerAccount =>
                new ProviderAccountSummary(providerAccount.Id, providerAccount.Name, providerAccount.ProviderType));
        return await query
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<Boolean> IProviderAccountQueries.ExistsByNameAsync(String name, Guid excludeId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.ProviderAccounts
            .Where(providerAccount => providerAccount.Name == name)
            .Where(providerAccount => providerAccount.Id != excludeId)
            .AnyAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<Boolean> IProviderAccountQueries.AnyForAccountAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return await _dbContext.Domains
            .Where(domain => domain.AccountId == accountId)
            .AnyAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<Boolean> ExistsAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return await _dbContext.ProviderAccounts
            .Where(providerAccount => providerAccount.Id == accountId)
            .AnyAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
