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
    /// <param name="account">The provider account entity to persist.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the account has been persisted.</returns>
    Task CreateAsync(ProviderAccount account, CancellationToken cancellationToken = default);
}