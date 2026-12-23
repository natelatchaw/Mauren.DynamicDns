using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Domains;
using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Queries;

/// <summary>
///     Entity Framework Core implementation of <see cref="IDomainQueries" /> backed by <see cref="AppDbContext" />.
/// </summary>
internal sealed class DomainQueries : IDomainQueries
{
    /// <summary>
    ///     The database context used to query domain projections.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DomainQueries" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query domain projections.</param>
    public DomainQueries(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    async Task<IReadOnlyCollection<DomainSummary>> IDomainQueries.GetSummariesAsync(CancellationToken cancellationToken)
    {
        IQueryable<DomainSummary> query = _dbContext.Domains
            .AsNoTracking()
            .OrderBy(domain => domain.Name)
            .Select(domain => new DomainSummary(domain.Id, domain.Name,
                new ProviderAccountSummary(domain.Account.Id, domain.Account.Name, domain.Account.ProviderType),
                domain.ZoneId));
        return await query
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<DomainSummary?> IDomainQueries.GetSummaryAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<DomainSummary> query = _dbContext.Domains
            .AsNoTracking()
            .Where(domain => domain.Id == id)
            .Select(domain => new DomainSummary(domain.Id, domain.Name,
                new ProviderAccountSummary(domain.Account.Id, domain.Account.Name, domain.Account.ProviderType),
                domain.ZoneId));
        return await query
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<Boolean> IDomainQueries.ExistsByNameAsync(
        String name,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        IQueryable<DomainEntity> query = _dbContext.Domains
            .AsNoTracking()
            .Where(domain => EF.Functions.Like(domain.Name, name));

        if (excludeId.HasValue)
        {
            query = query.Where(domain => domain.Id != excludeId.Value);
        }

        return await query
            .AnyAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
