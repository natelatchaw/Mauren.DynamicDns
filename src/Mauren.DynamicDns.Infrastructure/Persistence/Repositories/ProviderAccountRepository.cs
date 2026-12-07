using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Repositories;

/// <summary>
///     Entity Framework Core implementation of <see cref="IProviderAccountRepository" /> backed by <see cref="AppDbContext" />.
/// </summary>
public class ProviderAccountRepository : IProviderAccountRepository
{
    /// <summary>
    ///     The database context used to query and persist provider accounts.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccountRepository" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used to access provider accounts.</param>
    public ProviderAccountRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    async Task<IReadOnlyCollection<ProviderAccountSummary>> IProviderAccountRepository.GetSummariesAsync(
        CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountSummary> query = _dbContext.ProviderAccounts
            .AsNoTracking()
            .OrderBy(providerAccount => providerAccount.Name)
            .Select(providerAccount =>
                new ProviderAccountSummary(providerAccount.Id, providerAccount.Name, providerAccount.ProviderType));
        return await query.ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task<ProviderAccountSummary?> IProviderAccountRepository.GetSummaryAsync(Guid id,
        CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountSummary> query = _dbContext.ProviderAccounts
            .AsNoTracking()
            .Where(providerAccount => providerAccount.Id == id)
            .Select(providerAccount =>
                new ProviderAccountSummary(providerAccount.Id, providerAccount.Name, providerAccount.ProviderType));
        return await query.SingleOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task IProviderAccountRepository.CreateAsync(ProviderAccount providerAccount,
        CancellationToken cancellationToken)
    {
        await _dbContext.ProviderAccounts.AddAsync(providerAccount, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}