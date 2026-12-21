using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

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
    ///     The unit of work used to commit changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DeleteDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="domainRepository">The repository used to delete domain entities.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    public DeleteDomainCommandHandler(IDomainRepository domainRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(domainRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _domainRepository = domainRepository;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result> HandleAsync(DeleteDomainCommand command,
        CancellationToken cancellationToken = default)
    {
        Boolean isDeleted = await _domainRepository.DeleteAsync(command.Id, cancellationToken);
        if (!isDeleted)
        {
            Error error = Error.NotFound("Domain.NotFound", $"Domain '{command.Id}' was not found");
            return Result.Failure(error);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
