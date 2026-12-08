using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Domains;
using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Repositories;

/// <summary>
///     Entity Framework Core implementation of <see cref="IDomainRepository" /> backed by <see cref="AppDbContext" />.
/// </summary>
internal class DomainRepository : IDomainRepository
{
    /// <summary>
    ///     The credential protector used to decrypt credentials for hydrated <see cref="ProviderAccount" /> references.
    /// </summary>
    private readonly ICredentialProtector _credentialProtector;

    /// <summary>
    ///     The database context used to query and persist <see cref="DomainEntity" /> records.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DomainRepository" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used for persistence operations.</param>
    /// <param name="credentialProtector">The protector used to decrypt associated provider account credentials.</param>
    public DomainRepository(AppDbContext dbContext, ICredentialProtector credentialProtector)
    {
        _dbContext = dbContext;
        _credentialProtector = credentialProtector;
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
        DomainEntity domainEntity = new(domain.Name, domain.AccountId, domain.ZoneId);
        await _dbContext.Domains.AddAsync(domainEntity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task<Domain?> IDomainRepository.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<DomainEntity> query = _dbContext.Domains
            .AsNoTracking()
            .Include(domain => domain.Account)
            .Where(domain => domain.Id == id);
        DomainEntity? domainEntity = await query.SingleOrDefaultAsync(cancellationToken);
        if (domainEntity is null) return null;

        ProviderCredential providerCredential =
            _credentialProtector.Unprotect(domainEntity.Account.EncryptedCredential);
        ProviderAccount providerAccount = new(domainEntity.Account.Name, providerCredential)
        {
            Id = domainEntity.Account.Id
        };
        Domain domain = new(domainEntity.Name, providerAccount, domainEntity.ZoneId)
        {
            Id = domainEntity.Id
        };
        return domain;
    }

    /// <inheritdoc />
    async Task IDomainRepository.UpdateAsync(Domain domain, CancellationToken cancellationToken)
    {
        Object[] keyValues = [domain.Id];
        DomainEntity? domainEntity = await _dbContext.Domains.FindAsync(keyValues, cancellationToken);
        if (domainEntity is null) throw new KeyNotFoundException();
        domainEntity.Rename(domain.Name);
        domainEntity.ChangeZoneId(domain.ZoneId);
        domainEntity.ChangeAccountId(domain.AccountId);
    }

    /// <inheritdoc />
    async Task IDomainRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<DomainEntity> query = _dbContext.Domains
            .Where(domain => domain.Id == id);
        await query.ExecuteDeleteAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task IDomainRepository.SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}