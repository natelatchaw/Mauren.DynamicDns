using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Application.Abstractions.Scheduling;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="DeleteDomainCommand" /> by deleting the specified domain from persistence.
/// </summary>
internal sealed class DeleteDomainCommandHandler : ICommandHandler<DeleteDomainCommand>
{
    /// <summary>
    ///     The repository used to delete domain entities.
    /// </summary>
    private readonly IDomainRepository _domainRepository;

    /// <summary>
    ///     The scheduler used to remove Quartz jobs and triggers for deleted domains.
    /// </summary>
    private readonly IDomainSyncScheduler _domainSyncScheduler;

    /// <summary>
    ///     The unit of work used to commit changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DeleteDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="domainRepository">The repository used to delete domain entities.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    /// <param name="domainSyncScheduler">The scheduler used to remove Quartz jobs and triggers.</param>
    public DeleteDomainCommandHandler(IDomainRepository domainRepository, IUnitOfWork unitOfWork,
        IDomainSyncScheduler domainSyncScheduler)
    {
        ArgumentNullException.ThrowIfNull(domainRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(domainSyncScheduler);

        _domainRepository = domainRepository;
        _unitOfWork = unitOfWork;
        _domainSyncScheduler = domainSyncScheduler;
    }

    /// <inheritdoc />
    public async Task<Result> HandleAsync(DeleteDomainCommand command,
        CancellationToken cancellationToken = default)
    {
        Boolean isDeleted = await _domainRepository
            .DeleteAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (!isDeleted)
        {
            Error error = Error.NotFound("Domain.NotFound", $"Domain '{command.Id}' was not found");
            return Result.Failure(error);
        }

        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);

        await _domainSyncScheduler
            .UnscheduleDomainAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);

        return Result.Success();
    }
}
