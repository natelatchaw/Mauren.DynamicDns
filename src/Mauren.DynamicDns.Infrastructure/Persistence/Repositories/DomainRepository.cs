using Mauren.DynamicDns.Application.Abstractions.Persistence;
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
    void IDomainRepository.Add(Domain domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        DomainEntity domainEntity = new(domain.Id, domain.Name, domain.AccountId, domain.ZoneId);
        _dbContext.Domains.Add(domainEntity);
    }

    /// <inheritdoc />
    async Task IDomainRepository.CreateAsync(Domain domain, CancellationToken cancellationToken)
    {
        DomainEntity domainEntity = new(domain.Id, domain.Name, domain.AccountId, domain.ZoneId);
        await _dbContext.Domains
            .AddAsync(domainEntity, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<Domain?> IDomainRepository.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<DomainEntity> query = _dbContext.Domains
            .AsNoTracking()
            .Include(domain => domain.Account)
            .Where(domain => domain.Id == id);
        DomainEntity? domainEntity = await query
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        return domainEntity switch
        {
            not null => Hydrate(domainEntity),
            _ => null
        };
    }

    /// <inheritdoc />
    async Task IDomainRepository.UpdateAsync(Domain domain, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(domain);

        Object[] keyValues = [domain.Id];
        DomainEntity? domainEntity = await _dbContext.Domains
            .FindAsync(keyValues, cancellationToken)
            .ConfigureAwait(false);

        if (domainEntity is null)
        {
            throw new KeyNotFoundException($"Domain '{domain.Id}' was not found");
        }

        domainEntity.Rename(domain.Name);
        domainEntity.ChangeZoneId(domain.ZoneId);
        domainEntity.ChangeAccountId(domain.AccountId);
    }

    /// <inheritdoc />
    async Task<Boolean> IDomainRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Object[] keyValues = [id];
        DomainEntity? domainEntity = await _dbContext.Domains
            .FindAsync(keyValues, cancellationToken)
            .ConfigureAwait(false);
        if (domainEntity is null)
        {
            return false;
        }

        _dbContext.Domains.Remove(domainEntity);
        return true;
    }

    async Task<IReadOnlyCollection<Domain>> IDomainRepository.GetAllWithAccountsAsync(
        CancellationToken cancellationToken)
    {
        List<DomainEntity> domains = await _dbContext.Domains
            .AsNoTracking()
            .Include(domain => domain.Account)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return domains
            .Select(Hydrate)
            .ToList()
            .AsReadOnly();
    }

    /// <summary>
    ///     Hydrates a <see cref="Domain" /> aggregate and its decrypted <see cref="ProviderAccount" /> from a persistence entity.
    /// </summary>
    /// <param name="domainEntity">The persistence entity with an eagerly loaded <see cref="DomainEntity.Account" />.</param>
    /// <returns>The hydrated <see cref="Domain" /> aggregate.</returns>
    private Domain Hydrate(DomainEntity domainEntity)
    {
        ProviderCredential providerCredential =
            _credentialProtector.Unprotect(domainEntity.Account.EncryptedCredential);
        ProviderAccount providerAccount = new(domainEntity.Account.Name, providerCredential, domainEntity.Account.Id);
        return new Domain(domainEntity.Name, providerAccount, domainEntity.ZoneId, domainEntity.Id);
    }
}
