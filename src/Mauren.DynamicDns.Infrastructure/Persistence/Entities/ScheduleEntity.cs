namespace Mauren.DynamicDns.Infrastructure.Persistence.Entities;

/// <summary>
///     Persistence entity representing a stored sync schedule in the <c>Schedules</c> table.
/// </summary>
internal sealed class ScheduleEntity
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ScheduleEntity" /> class for Entity Framework Core materialization.
    /// </summary>
    private ScheduleEntity()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ScheduleEntity" /> class.
    /// </summary>
    /// <param name="id">The unique identifier of the schedule record.</param>
    /// <param name="domainId">The identifier of the associated <see cref="DomainEntity" />.</param>
    /// <param name="cronExpression">The Quartz cron expression defining when the domain is synchronized.</param>
    public ScheduleEntity(Guid id, Guid domainId, String cronExpression)
    {
        Id = id;
        DomainId = domainId;
        CronExpression = cronExpression;
    }

    /// <summary>
    ///     The unique identifier of the persisted schedule record.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The foreign key identifier of the associated <see cref="DomainEntity" />.
    /// </summary>
    public Guid DomainId { get; private set; }

    /// <summary>
    ///     The navigation reference to the associated <see cref="DomainEntity" />.
    /// </summary>
    public DomainEntity Domain { get; private set; } = null!;

    /// <summary>
    ///     The Quartz cron expression defining when the domain is synchronized.
    /// </summary>
    public String CronExpression { get; init; } = String.Empty;
}
