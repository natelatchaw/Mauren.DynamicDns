using Mauren.DynamicDns.Application.Features.Domains;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines persistence operations for <see cref="Domain" /> entities.
/// </summary>
public interface IDomainRepository
{
    /// <summary>
    ///     Retrieves summary projections for all configured domains.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>A read-only collection of <see cref="DomainSummary" /> projections.</returns>
    Task<IReadOnlyCollection<DomainSummary>> GetSummariesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a summary projection for the domain with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the domain.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>The matching <see cref="DomainSummary" />, or <see langword="null" /> if no domain exists with <paramref name="id" />.</returns>
    Task<DomainSummary?> GetSummaryAsync(Guid id, CancellationToken cancellationToken = default);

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
    ///     Stages updates to an existing <see cref="Domain" /> entity to be persisted when <see cref="SaveChangesAsync" /> is called.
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
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Flushes any pending tracked changes to the underlying data store.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the save operation.</param>
    /// <returns>A task that completes when pending changes have been saved.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}