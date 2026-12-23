using Mauren.DynamicDns.Application.Features.Schedules;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Abstractions.Persistence;

/// <summary>
///     Defines read-only query operations for <see cref="Schedule" /> projections.
/// </summary>
public interface IScheduleQueries
{
    /// <summary>
    ///     Retrieves summary projections of all schedules configured for the specified domain.
    /// </summary>
    /// <param name="domainId">The unique identifier of the domain.</param>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>A read-only collection of <see cref="ScheduleSummary" /> items for the domain.</returns>
    Task<IReadOnlyCollection<ScheduleSummary>> GetSummariesByDomainIdAsync(Guid domainId,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves summary projections of all configured schedules across all domains.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the query.</param>
    /// <returns>A read-only collection of all <see cref="ScheduleSummary" /> items.</returns>
    Task<IReadOnlyCollection<ScheduleSummary>> GetAllSummariesAsync(CancellationToken cancellationToken = default);
}
