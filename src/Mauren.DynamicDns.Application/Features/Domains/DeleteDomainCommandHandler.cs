using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="DeleteDomainCommand" /> by deleting the specified domain from persistence.
/// </summary>
public class DeleteDomainCommandHandler : ICommandHandler<DeleteDomainCommand, Result>
{
    /// <summary>
    ///     The repository used to delete domain entities.
    /// </summary>
    private readonly IDomainRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DeleteDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to delete domain entities.</param>
    public DeleteDomainCommandHandler(IDomainRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result> ICommandHandler<DeleteDomainCommand, Result>.HandleAsync(DeleteDomainCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            await _repository.DeleteAsync(command.Id, cancellationToken);
            return Result.Success();
        }
        catch (Exception exception)
        {
            return Result.Failure(exception.Message);
        }
    }
}