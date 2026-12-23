using Mauren.DynamicDns.Application.Abstractions.Persistence;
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
    void IProviderAccountRepository.Add(ProviderAccount providerAccount)
    {
        ArgumentNullException.ThrowIfNull(providerAccount);

        String encryptedCredential = _credentialProtector.Protect(providerAccount.Credential);
        ProviderAccountEntity providerAccountEntity = new(providerAccount.Id, providerAccount.Name,
            providerAccount.ProviderType, encryptedCredential);
        _dbContext.ProviderAccounts.Add(providerAccountEntity);
    }

    /// <inheritdoc />
    async Task IProviderAccountRepository.CreateAsync(ProviderAccount providerAccount,
        CancellationToken cancellationToken)
    {
        String encryptedCredential = _credentialProtector.Protect(providerAccount.Credential);
        ProviderAccountEntity accountEntity =
            new(providerAccount.Id, providerAccount.Name, providerAccount.ProviderType, encryptedCredential);
        await _dbContext.ProviderAccounts
            .AddAsync(accountEntity, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<ProviderAccount?> IProviderAccountRepository.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        IQueryable<ProviderAccountEntity> query = _dbContext.ProviderAccounts
            .AsNoTracking()
            .Where(providerAccount => providerAccount.Id == id);
        ProviderAccountEntity? providerAccountEntity = await query
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        if (providerAccountEntity is null)
        {
            return null;
        }

        ProviderCredential credential = _credentialProtector.Unprotect(providerAccountEntity.EncryptedCredential);
        ProviderAccount providerAccount = new(providerAccountEntity.Name, credential, providerAccountEntity.Id);
        return providerAccount;
    }

    /// <inheritdoc />
    async Task IProviderAccountRepository.UpdateAsync(ProviderAccount providerAccount,
        CancellationToken cancellationToken)
    {
        Object[] keyValues = [providerAccount.Id];
        ProviderAccountEntity? providerAccountEntity = await _dbContext.ProviderAccounts
            .FindAsync(keyValues, cancellationToken)
            .ConfigureAwait(false);
        if (providerAccountEntity is null)
        {
            throw new KeyNotFoundException($"Provider account '{providerAccount.Id}' was not found");
        }

        providerAccountEntity.Rename(providerAccount.Name);
        providerAccountEntity.SetProviderType(providerAccount.ProviderType);
        String encryptedCredential = _credentialProtector.Protect(providerAccount.Credential);
        providerAccountEntity.SetEncryptedCredential(encryptedCredential);
    }

    /// <inheritdoc />
    async Task<Boolean> IProviderAccountRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Object[] keyValues = [id];
        ProviderAccountEntity? providerAccountEntity = await _dbContext.ProviderAccounts
            .FindAsync(keyValues, cancellationToken)
            .ConfigureAwait(false);

        if (providerAccountEntity is null)
        {
            return false;
        }

        _dbContext.ProviderAccounts.Remove(providerAccountEntity);
        return true;
    }
}
