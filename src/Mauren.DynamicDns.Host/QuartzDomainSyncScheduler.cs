using Mauren.DynamicDns.Application.Abstractions.Scheduling;
using Mauren.DynamicDns.Host.Jobs;
using Quartz;

namespace Mauren.DynamicDns.Host;

/// <summary>
///     Quartz-backed implementation of <see cref="IDomainSyncScheduler" />.
/// </summary>
public class QuartzDomainSyncScheduler : IDomainSyncScheduler
{
    /// <summary>
    ///     The logger used for scheduler diagnostics.
    /// </summary>
    private readonly ILogger<QuartzDomainSyncScheduler> _logger;

    /// <summary>
    ///     The Quartz scheduler factory used to obtain the active <see cref="IScheduler" /> instance.
    /// </summary>
    private readonly ISchedulerFactory _schedulerFactory;

    /// <summary>
    ///     Initializes a new instance of the <see cref="QuartzDomainSyncScheduler" /> class.
    /// </summary>
    /// <param name="logger">The logger used for scheduler diagnostics.</param>
    /// <param name="schedulerFactory">The Quartz scheduler factory.</param>
    public QuartzDomainSyncScheduler(ILogger<QuartzDomainSyncScheduler> logger, ISchedulerFactory schedulerFactory)
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(schedulerFactory);

        _logger = logger;
        _schedulerFactory = schedulerFactory;
    }

    /// <inheritdoc />
    async Task IDomainSyncScheduler.ScheduleAsync(Guid scheduleId, Guid domainId, String cronExpression,
        CancellationToken cancellationToken)
    {
        IScheduler scheduler = await _schedulerFactory
            .GetScheduler(cancellationToken)
            .ConfigureAwait(false);

        JobKey jobKey = GetJobKey(domainId);
        IJobDetail job = JobBuilder.Create<UpdateDnsRecordJob>()
            .WithIdentity(jobKey)
            .UsingJobData(UpdateDnsRecordJob.DomainIdKey, domainId)
            .StoreDurably()
            .DisallowConcurrentExecution()
            .Build();
        await scheduler
            .AddJob(job, new AddJobOptions { Replace = true }, cancellationToken)
            .ConfigureAwait(false);

        TriggerKey triggerKey = GetTriggerKey(scheduleId);
        ITrigger trigger = TriggerBuilder.Create()
            .WithIdentity(triggerKey)
            .ForJob(jobKey)
            .WithCronSchedule(cronExpression)
            .Build();
        await scheduler
            .ScheduleJob(trigger, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task IDomainSyncScheduler.UnscheduleAsync(Guid scheduleId, CancellationToken cancellationToken)
    {
        IScheduler scheduler = await _schedulerFactory
            .GetScheduler(cancellationToken)
            .ConfigureAwait(false);

        TriggerKey triggerKey = GetTriggerKey(scheduleId);
        await scheduler
            .UnscheduleJob(triggerKey, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    async Task IDomainSyncScheduler.UnscheduleDomainAsync(Guid domainId, CancellationToken cancellationToken)
    {
        IScheduler scheduler = await _schedulerFactory
            .GetScheduler(cancellationToken)
            .ConfigureAwait(false);

        JobKey jobKey = GetJobKey(domainId);
        await scheduler
            .DeleteJob(jobKey, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    ///     Builds the Quartz <see cref="JobKey" /> for the specified domain.
    /// </summary>
    /// <param name="domainId">The unique identifier of the domain.</param>
    /// <returns>The <see cref="JobKey" /> identifying the domain's sync job.</returns>
    private static JobKey GetJobKey(Guid domainId)
    {
        return new JobKey($"domain-{domainId}", "dns-sync");
    }

    /// <summary>
    ///     Builds the Quartz <see cref="TriggerKey" /> for the specified schedule.
    /// </summary>
    /// <param name="scheduleId">The unique identifier of the schedule.</param>
    /// <returns>The <see cref="TriggerKey" /> identifying the schedule's trigger.</returns>
    private static TriggerKey GetTriggerKey(Guid scheduleId)
    {
        return new TriggerKey($"schedule-{scheduleId}", "dns-sync");
    }
}
