namespace Mauren.DynamicDns.Application.Abstractions.Scheduling;

/// <summary>
///     Manages Quartz jobs and triggers for domain DNS synchronization schedules.
/// </summary>
public interface IDomainSyncScheduler
{
    /// <summary>
    ///     Schedules or updates a cron trigger for the specified domain sync schedule.
    /// </summary>
    /// <param name="scheduleId">The unique identifier of the schedule.</param>
    /// <param name="domainId">The unique identifier of the domain to synchronize.</param>
    /// <param name="cronExpression">The Quartz cron expression defining when the trigger fires.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the job and trigger have been scheduled.</returns>
    Task ScheduleAsync(Guid scheduleId, Guid domainId, String cronExpression,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Removes the trigger for the specified schedule.
    /// </summary>
    /// <param name="scheduleId">The unique identifier of the schedule to unschedule.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the trigger has been unscheduled.</returns>
    Task UnscheduleAsync(Guid scheduleId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes the Quartz job and all associated triggers for the specified domain.
    /// </summary>
    /// <param name="domainId">The unique identifier of the domain to unschedule.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A task that completes when the domain's job has been deleted.</returns>
    Task UnscheduleDomainAsync(Guid domainId, CancellationToken cancellationToken = default);
}
