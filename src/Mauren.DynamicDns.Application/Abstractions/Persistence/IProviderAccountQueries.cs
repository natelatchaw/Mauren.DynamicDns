using Mauren.DynamicDns.Application.Features.Providers;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines read-only query operations for provider account projections.
/// </summary>
public interface IProviderAccountQueries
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
    ///     Determines whether any provider account other than <paramref name="excludeId" /> uses the specified
    ///     <paramref name="commandName" />.
    /// </summary>
    /// <param name="commandName">The display name to check for uniqueness.</param>
    /// <param name="excludeId">The identifier of an existing account to exclude from the check.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns><see langword="true" /> if another account has the same name; otherwise <see langword="false" />.</returns>
    Task<Boolean> ExistsByNameAsync(String commandName, Guid excludeId, CancellationToken cancellationToken);

    /// <summary>
    ///     Determines whether any configured domain references the provider account with <paramref name="commandId" />.
    /// </summary>
    /// <param name="commandId">The unique identifier of the provider account.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns><see langword="true" /> if at least one domain references the account; otherwise <see langword="false" />.</returns>
    Task<Boolean> AnyForAccountAsync(Guid commandId, CancellationToken cancellationToken);

    /// <summary>
    ///     Determines whether a provider account with the specified <paramref name="accountId" /> exists.
    /// </summary>
    /// <param name="accountId">The unique identifier of the provider account.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns><see langword="true" /> if the account exists; otherwise <see langword="false" />.</returns>
    Task<Boolean> ExistsAsync(Guid accountId, CancellationToken cancellationToken);
}
