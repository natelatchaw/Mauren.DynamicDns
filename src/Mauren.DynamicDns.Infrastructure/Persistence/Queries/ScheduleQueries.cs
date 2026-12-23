using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Features.Schedules;
using Microsoft.EntityFrameworkCore;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Queries;

/// <summary>
///     Entity Framework Core implementation of <see cref="IScheduleQueries" />.
/// </summary>
internal sealed class ScheduleQueries : IScheduleQueries
{
    /// <summary>
    ///     The database context used to query schedule records.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ScheduleQueries" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used to query schedule records.</param>
    public ScheduleQueries(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    async Task<IReadOnlyCollection<ScheduleSummary>> IScheduleQueries.GetSummariesByDomainIdAsync(Guid domainId,
        CancellationToken cancellationToken)
    {
        IQueryable<ScheduleSummary> query = _dbContext.Schedules
            .AsNoTracking()
            .Where(schedule => schedule.DomainId == domainId)
            .OrderBy(schedule => schedule.Id)
            .Select(schedule => new ScheduleSummary(schedule.Id, schedule.DomainId, schedule.CronExpression));
        return await query
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<IReadOnlyCollection<ScheduleSummary>> IScheduleQueries.GetAllSummariesAsync(
        CancellationToken cancellationToken)
    {
        IQueryable<ScheduleSummary> query = _dbContext.Schedules
            .AsNoTracking()
            .OrderBy(schedule => schedule.Id)
            .Select(schedule => new ScheduleSummary(schedule.Id, schedule.DomainId, schedule.CronExpression));
        return await query
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
