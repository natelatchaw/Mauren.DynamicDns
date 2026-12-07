using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="CreateDomainCommand" /> by creating and persisting a new <see cref="Domain" /> entity.
/// </summary>
public class CreateDomainCommandHandler : ICommandHandler<CreateDomainCommand, Result>
{
    /// <summary>
    ///     The repository used to persist new domain entities.
    /// </summary>
    private readonly IDomainRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CreateDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to persist domain entities.</param>
    public CreateDomainCommandHandler(IDomainRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result> ICommandHandler<CreateDomainCommand, Result>.HandleAsync(CreateDomainCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            Domain domain = new Domain(command.Name, command.AccountId, command.ZoneId);
            await _repository.CreateAsync(domain, cancellationToken);

            return Result.Success();
        }
        catch (Exception exception)
        {
            return Result.Failure(exception.Message);
        }
    }
}