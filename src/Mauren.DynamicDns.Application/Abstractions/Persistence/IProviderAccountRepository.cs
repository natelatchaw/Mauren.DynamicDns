using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines persistence operations for <see cref="ProviderAccount" /> entities.
/// </summary>
public interface IProviderAccountRepository
{
    /// <summary>
    ///     Stages a new <see cref="ProviderAccount" /> for insertion on the next
    ///     <see cref="IUnitOfWork.SaveChangesAsync" /> call.
    /// </summary>
    /// <param name="providerAccount">The provider account entity to stage.</param>
    void Add(ProviderAccount providerAccount);

    /// <summary>
    ///     Persists a new <see cref="ProviderAccount" /> to the underlying data store.
    /// </summary>
    /// <param name="providerAccount">The provider account entity to persist.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the account has been added.</returns>
    Task CreateAsync(ProviderAccount providerAccount, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a <see cref="ProviderAccount" /> entity with its decrypted credentials by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the provider account.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>The matching <see cref="ProviderAccount" />, or <see langword="null" /> if not found.</returns>
    Task<ProviderAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Stages updates to an existing <see cref="ProviderAccount" /> entity to be persisted when
    ///     <see cref="IUnitOfWork.SaveChangesAsync" /> is called.
    /// </summary>
    /// <param name="providerAccount">The modified provider account entity to update.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the update has been staged.</returns>
    /// <exception cref="KeyNotFoundException">No provider account exists with <see cref="ProviderAccount.Id" />.</exception>
    Task UpdateAsync(ProviderAccount providerAccount, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes the <see cref="ProviderAccount" /> with the specified identifier, if it exists.
    /// </summary>
    /// <param name="id">The unique identifier of the provider account to delete.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the deletion has been processed.</returns>
    Task<Boolean> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
