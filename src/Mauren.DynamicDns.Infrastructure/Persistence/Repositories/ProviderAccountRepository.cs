using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Repositories;

/// <summary>
///     Entity Framework Core implementation of <see cref="IProviderAccountRepository" /> backed by <see cref="AppDbContext" />.
/// </summary>
internal class ProviderAccountRepository : IProviderAccountRepository
{
    /// <summary>
    ///     The credential protector used to encrypt and decrypt stored provider credentials.
    /// </summary>
    private readonly ICredentialProtector _credentialProtector;

    /// <summary>
    ///     The database context used to query and persist <see cref="ProviderAccountEntity" /> records.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccountRepository" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used to access provider accounts.</param>
    /// <param name="credentialProtector">The protector used to encrypt and decrypt provider credentials.</param>
    public ProviderAccountRepository(AppDbContext dbContext, ICredentialProtector credentialProtector)
    {
        _dbContext = dbContext;
        _credentialProtector = credentialProtector;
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
        String encryptedCredential = _credentialProtector.Protect(providerAccount.Credential);
        ProviderAccountEntity accountEntity =
            new(providerAccount.Name, providerAccount.ProviderType, encryptedCredential);
        await _dbContext.ProviderAccounts.AddAsync(accountEntity, cancellationToken);
    }

    /// <inheritdoc />
    async Task<ProviderAccount?> IProviderAccountRepository.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountEntity> query = _dbContext.ProviderAccounts
            .AsNoTracking()
            .Where(domain => domain.Id == id);
        ProviderAccountEntity? providerAccountEntity = await query.SingleOrDefaultAsync(cancellationToken);
        if (providerAccountEntity is null) return null;

        ProviderCredential credential = _credentialProtector.Unprotect(providerAccountEntity.EncryptedCredential);
        ProviderAccount providerAccount = new(providerAccountEntity.Name, credential)
        {
            Id = providerAccountEntity.Id,
            ProviderType = providerAccountEntity.ProviderType
        };
        return providerAccount;
    }

    /// <inheritdoc />
    async Task IProviderAccountRepository.UpdateAsync(ProviderAccount providerAccount,
        CancellationToken cancellationToken)
    {
        Object[] keyValues = [providerAccount.Id];
        ProviderAccountEntity? providerAccountEntity =
            await _dbContext.ProviderAccounts.FindAsync(keyValues, cancellationToken);
        if (providerAccountEntity is null) throw new KeyNotFoundException();
        providerAccountEntity.Rename(providerAccount.Name);
        providerAccountEntity.SetProviderType(providerAccount.ProviderType);
        String encryptedCredential = _credentialProtector.Protect(providerAccount.Credential);
        providerAccountEntity.SetEncryptedCredential(encryptedCredential);
    }

    /// <inheritdoc />
    async Task IProviderAccountRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountEntity> query = _dbContext.ProviderAccounts
            .Where(providerAccount => providerAccount.Id == id);
        await query.ExecuteDeleteAsync(cancellationToken);
    }

    /// <inheritdoc />
    async Task IProviderAccountRepository.SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}