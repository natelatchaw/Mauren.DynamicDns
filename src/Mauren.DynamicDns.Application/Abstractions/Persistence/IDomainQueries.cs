using Mauren.DynamicDns.Application.Features.Domains;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines read-only query operations for domain projections.
/// </summary>
public interface IDomainQueries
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
    ///     Determines whether any configured domain uses the specified <paramref name="name" />, optionally excluding
    ///     <paramref name="excludeId" />.
    /// </summary>
    /// <param name="name">The domain name to check for uniqueness.</param>
    /// <param name="excludeId">An optional domain identifier to exclude from the check.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns><see langword="true" /> if a matching domain exists; otherwise <see langword="false" />.</returns>
    Task<Boolean> ExistsByNameAsync(String name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
