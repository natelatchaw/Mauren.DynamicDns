using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Handles <see cref="GetDomainSchedulesQuery" /> by retrieving summary projections of all schedules
///     configured for the requested domain.
/// </summary>
internal sealed class
    GetDomainSchedulesQueryHandler : IQueryHandler<GetDomainSchedulesQuery, IReadOnlyCollection<ScheduleSummary>>
{
    /// <summary>
    ///     The query service used to retrieve schedule summaries.
    /// </summary>
    private readonly IScheduleQueries _scheduleQueries;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetDomainSchedulesQueryHandler" /> class.
    /// </summary>
    /// <param name="scheduleQueries">The query service used to retrieve schedule summaries.</param>
    public GetDomainSchedulesQueryHandler(IScheduleQueries scheduleQueries)
    {
        _scheduleQueries = scheduleQueries;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyCollection<ScheduleSummary>>> HandleAsync(GetDomainSchedulesQuery query,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<ScheduleSummary> results = await _scheduleQueries
            .GetSummariesByDomainIdAsync(query.DomainId, cancellationToken)
            .ConfigureAwait(false);
        return Result.Success(results);
    }
}
