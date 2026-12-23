using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines persistence operations for <see cref="Domain" /> entities.
/// </summary>
public interface IDomainRepository
{
    /// <summary>
    ///     Stages a new <see cref="Domain" /> for insertion on the next <see cref="IUnitOfWork.SaveChangesAsync" /> call.
    /// </summary>
    /// <param name="domain">The domain entity to stage.</param>
    void Add(Domain domain);

    /// <summary>
    ///     Persists a new <see cref="Domain" /> to the underlying data store.
    /// </summary>
    /// <param name="domain">The domain entity to persist.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the domain has been persisted.</returns>
    Task CreateAsync(Domain domain, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a <see cref="Domain" /> entity, including its associated <see cref="ProviderAccount" />, by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the domain.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>The matching <see cref="Domain" />, or <see langword="null" /> if not found.</returns>
    Task<Domain?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Stages updates to an existing <see cref="Domain" /> entity to be persisted when
    ///     <see cref="IUnitOfWork.SaveChangesAsync" /> is called.
    /// </summary>
    /// <param name="domain">The modified domain entity to update.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the update has been staged.</returns>
    /// <exception cref="KeyNotFoundException">No domain exists with <see cref="Domain.Id" />.</exception>
    Task UpdateAsync(Domain domain, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes the <see cref="Domain" /> with the specified identifier, if it exists.
    /// </summary>
    /// <param name="id">The unique identifier of the domain to delete.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the deletion has been processed.</returns>
    Task<Boolean> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves all configured <see cref="Domain" /> aggregates along with their managing
    ///     <see cref="ProviderAccount" /> and decrypted credentials.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>A read-only collection of <see cref="Domain" /> aggregates with hydrated accounts.</returns>
    Task<IReadOnlyCollection<Domain>> GetAllWithAccountsAsync(CancellationToken cancellationToken = default);
}
