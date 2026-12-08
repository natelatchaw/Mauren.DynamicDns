using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines persistence operations for <see cref="ProviderAccount" /> entities.
/// </summary>
public interface IProviderAccountRepository
{
    /// <summary>
    ///     Retrieves summary projections for all configured provider accounts.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>A read-only collection of <see cref="ProviderAccountSummary" /> projections.</returns>
    Task<IReadOnlyCollection<ProviderAccountSummary>> GetSummariesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a summary projection for the provider account with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the provider account.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>The matching <see cref="ProviderAccountSummary" />, or <see langword="null" /> if no account exists with <paramref name="id" />.</returns>
    Task<ProviderAccountSummary?> GetSummaryAsync(Guid id, CancellationToken cancellationToken = default);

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
    ///     Stages updates to an existing <see cref="ProviderAccount" /> entity to be persisted when <see cref="SaveChangesAsync" /> is called.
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
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Flushes any pending tracked changes to the underlying data store.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the save operation.</param>
    /// <returns>A task that completes when pending changes have been saved.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}