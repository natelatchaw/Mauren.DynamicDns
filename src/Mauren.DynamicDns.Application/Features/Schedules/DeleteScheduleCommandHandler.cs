using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Abstractions.Scheduling;

namespace Mauren.DynamicDns.Application.Features.Schedules;

/// <summary>
///     Handles <see cref="DeleteScheduleCommand" /> by removing an existing <see cref="Core.Entities.Schedule" />.
/// </summary>
internal sealed class DeleteScheduleCommandHandler : ICommandHandler<DeleteScheduleCommand>
{
    /// <summary>
    ///     The scheduler used to remove Quartz triggers for deleted schedules.
    /// </summary>
    private readonly IDomainSyncScheduler _domainSyncScheduler;

    /// <summary>
    ///     The repository used to stage schedule deletions.
    /// </summary>
    private readonly IScheduleRepository _scheduleRepository;

    /// <summary>
    ///     The unit of work used to commit persisted schedule deletions.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DeleteScheduleCommandHandler" /> class.
    /// </summary>
    /// <param name="scheduleRepository">The repository used to stage schedule deletions.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    /// <param name="domainSyncScheduler">The scheduler used to remove Quartz triggers.</param>
    public DeleteScheduleCommandHandler(IScheduleRepository scheduleRepository, IUnitOfWork unitOfWork,
        IDomainSyncScheduler domainSyncScheduler)
    {
        ArgumentNullException.ThrowIfNull(scheduleRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(domainSyncScheduler);

        _scheduleRepository = scheduleRepository;
        _unitOfWork = unitOfWork;
        _domainSyncScheduler = domainSyncScheduler;
    }

    /// <inheritdoc />
    public async Task<Result> HandleAsync(DeleteScheduleCommand command, CancellationToken cancellationToken = default)
    {
        Boolean isDeleted = await _scheduleRepository
            .DeleteAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (!isDeleted)
        {
            Error error = Error.NotFound("Schedule.NotFound", $"Schedule '{command.Id}' was not found");
            return Result.Failure(error);
        }

        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);

        await _domainSyncScheduler
            .UnscheduleAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);

        return Result.Success();
    }
}
