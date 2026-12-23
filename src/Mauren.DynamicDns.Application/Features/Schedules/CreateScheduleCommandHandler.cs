using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Abstractions.Scheduling;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Handles <see cref="CreateScheduleCommand" /> by creating and persisting a new <see cref="Schedule" />.
/// </summary>
internal sealed class CreateScheduleCommandHandler : ICommandHandler<CreateScheduleCommand, Guid>
{
    /// <summary>
    ///     The scheduler used to register Quartz triggers for newly created schedules.
    /// </summary>
    private readonly IDomainSyncScheduler _domainSyncScheduler;

    /// <summary>
    ///     The query service used to inspect existing schedules.
    /// </summary>
    private readonly IScheduleQueries _scheduleQueries;

    /// <summary>
    ///     The repository used to stage new schedule records.
    /// </summary>
    private readonly IScheduleRepository _scheduleRepository;

    /// <summary>
    ///     The unit of work used to commit persisted schedule changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CreateScheduleCommandHandler" /> class.
    /// </summary>
    /// <param name="scheduleRepository">The repository used to stage new schedule records.</param>
    /// <param name="scheduleQueries">The query service used to inspect existing schedules.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    /// <param name="domainSyncScheduler">The scheduler used to register Quartz triggers.</param>
    public CreateScheduleCommandHandler(IScheduleRepository scheduleRepository, IScheduleQueries scheduleQueries,
        IUnitOfWork unitOfWork, IDomainSyncScheduler domainSyncScheduler)
    {
        ArgumentNullException.ThrowIfNull(scheduleRepository);
        ArgumentNullException.ThrowIfNull(scheduleQueries);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(domainSyncScheduler);

        _scheduleRepository = scheduleRepository;
        _scheduleQueries = scheduleQueries;
        _unitOfWork = unitOfWork;
        _domainSyncScheduler = domainSyncScheduler;
    }

    /// <inheritdoc />
    public async Task<Result<Guid>> HandleAsync(CreateScheduleCommand command,
        CancellationToken cancellationToken = default)
    {
        Schedule schedule = new(command.DomainId, command.CronExpression);
        _scheduleRepository.Add(schedule);
        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);

        await _domainSyncScheduler
            .ScheduleAsync(schedule.Id, schedule.DomainId, schedule.CronExpression, cancellationToken)
            .ConfigureAwait(false);

        return Result.Success(schedule.Id);
    }
}
