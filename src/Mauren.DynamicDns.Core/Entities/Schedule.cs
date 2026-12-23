namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Represents a Quartz cron schedule entry associated with a <see cref="Entities.Domain" />.
/// </summary>
public class Schedule
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Schedule" /> class for the specified domain identifier.
    /// </summary>
    /// <param name="domainId">The unique identifier of the associated domain.</param>
    /// <param name="cronExpression">The Quartz cron expression defining when the domain is synchronized.</param>
    /// <param name="id">An optional schedule identifier; if omitted, a new version 7 GUID is generated.</param>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="domainId" /> or <paramref name="id" /> is <see cref="Guid.Empty" />,
    ///     or when <paramref name="cronExpression" /> is null or whitespace.
    /// </exception>
    public Schedule(Guid domainId, String cronExpression, Guid? id = null)
    {
        if (domainId == Guid.Empty)
        {
            throw new ArgumentException("Domain ID cannot be empty.", nameof(domainId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(cronExpression);

        if (id == Guid.Empty)
        {
            throw new ArgumentException("ID cannot be empty.", nameof(id));
        }

        Id = id ?? Guid.CreateVersion7();
        DomainId = domainId;
        CronExpression = cronExpression;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Schedule" /> class for the specified <see cref="Entities.Domain" />.
    /// </summary>
    /// <param name="domain">The associated domain entity.</param>
    /// <param name="cronExpression">The Quartz cron expression defining when the domain is synchronized.</param>
    /// <param name="id">An optional schedule identifier; if omitted, a new version 7 GUID is generated.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="domain" /> is <see langword="null" />.</exception>
    public Schedule(Domain domain, String cronExpression, Guid? id = null) :
        this(
            domainId: (domain ?? throw new ArgumentNullException(nameof(domain))).Id,
            cronExpression: cronExpression,
            id: id)
    {
        Domain = domain;
    }

    /// <summary>
    ///     The unique identifier of this schedule.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The unique identifier of the <see cref="Entities.Domain" /> this schedule belongs to.
    /// </summary>
    public Guid DomainId { get; private set; }

    /// <summary>
    ///     The optional navigation reference to the associated <see cref="Entities.Domain" />.
    /// </summary>
    public Domain? Domain { get; private set; }

    /// <summary>
    ///     The Quartz cron expression defining when the domain is synchronized.
    /// </summary>
    public String CronExpression { get; private set; }

    /// <summary>
    ///     Updates the Quartz cron expression for this schedule.
    /// </summary>
    /// <param name="cronExpression">The new Quartz cron expression.</param>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="cronExpression" /> is null or whitespace.
    /// </exception>
    public void ChangeSchedule(String cronExpression)
    {
        if (String.IsNullOrWhiteSpace(cronExpression))
        {
            throw new ArgumentException("Invalid schedule expression.", nameof(cronExpression));
        }

        CronExpression = cronExpression;
    }
}
