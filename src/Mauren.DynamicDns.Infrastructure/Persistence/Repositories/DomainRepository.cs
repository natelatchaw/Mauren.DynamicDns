using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Domains;
using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Repositories;

/// <summary>
///     Entity Framework Core implementation of <see cref="IDomainRepository" /> backed by <see cref="AppDbContext" />.
/// </summary>
public class DomainRepository : IDomainRepository
{
    /// <summary>
    ///     The database context used to query and persist <see cref="Domain" /> entities.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DomainRepository" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used for persistence operations.</param>
    public DomainRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    async Task<IReadOnlyCollection<DomainSummary>> IDomainRepository.GetSummariesAsync(
        CancellationToken cancellationToken)
    {
        IQueryable<DomainSummary> query = _dbContext.Domains
            .AsNoTracking()
            .OrderBy(domain => domain.Name)
            .Select(domain => new DomainSummary(domain.Id, domain.Name,
                new ProviderAccountSummary(domain.Account.Id, domain.Account.Name, domain.Account.ProviderType),
                domain.ZoneId));
        return await query.ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task<DomainSummary?> IDomainRepository.GetSummaryAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<DomainSummary> query = _dbContext.Domains
            .AsNoTracking()
            .Where(domain => domain.Id == id)
            .Select(domain => new DomainSummary(domain.Id, domain.Name,
                new ProviderAccountSummary(domain.Account.Id, domain.Account.Name, domain.Account.ProviderType),
                domain.ZoneId));
        return await query.SingleOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task IDomainRepository.CreateAsync(Domain domain, CancellationToken cancellationToken)
    {
        await _dbContext.Domains.AddAsync(domain, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task<Domain?> IDomainRepository.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Object[] keyValues = [id];
        Domain? result = await _dbContext.Domains.FindAsync(keyValues, cancellationToken);
        return result;
    }

    /// <inheritdoc />
    async Task IDomainRepository.UpdateAsync(Domain domain, CancellationToken cancellationToken)
    {
        _dbContext.Update(domain);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task IDomainRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<Domain> query = _dbContext.Domains
            .AsNoTracking()
            .Where(domain => domain.Id == id);
        Domain? result = await query.SingleOrDefaultAsync(cancellationToken);
        if (result != null)
        {
            _dbContext.Domains.Remove(result);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    /// <inheritdoc />
    async Task IDomainRepository.SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}