using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.Persistence.Entities;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Repositories;

/// <summary>
///     Entity Framework Core implementation of <see cref="IScheduleRepository" />.
/// </summary>
internal class ScheduleRepository : IScheduleRepository
{
    /// <summary>
    ///     The database context used to stage schedule persistence changes.
    /// </summary>
    private readonly AppDbContext _dbContext;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ScheduleRepository" /> class.
    /// </summary>
    /// <param name="dbContext">The database context used to stage schedule persistence changes.</param>
    public ScheduleRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    void IScheduleRepository.Add(Schedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        ScheduleEntity scheduleEntity = new(schedule.Id, schedule.DomainId, schedule.CronExpression);
        _dbContext.Schedules.Add(scheduleEntity);
    }

    /// <inheritdoc />
    async Task IScheduleRepository.CreateAsync(Schedule schedule, CancellationToken cancellationToken)
    {
        ScheduleEntity scheduleEntity = new(schedule.Id, schedule.DomainId, schedule.CronExpression);
        await _dbContext.Schedules
            .AddAsync(scheduleEntity, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task<Boolean> IScheduleRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Object[] keyValues = [id];
        ScheduleEntity? scheduleEntity = await _dbContext.Schedules
            .FindAsync(keyValues, cancellationToken)
            .ConfigureAwait(false);
        if (scheduleEntity is null)
        {
            return false;
        }

        _dbContext.Schedules.Remove(scheduleEntity);
        return true;
    }
}
