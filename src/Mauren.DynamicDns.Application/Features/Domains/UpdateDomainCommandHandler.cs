using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="UpdateDomainCommand" /> by loading and updating an existing <see cref="Domain" /> entity.
/// </summary>
public class UpdateDomainCommandHandler : ICommandHandler<UpdateDomainCommand, Result>
{
    /// <summary>
    ///     The repository used to load and update domain entities.
    /// </summary>
    private readonly IDomainRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="UpdateDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to load and update domain entities.</param>
    public UpdateDomainCommandHandler(IDomainRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result> ICommandHandler<UpdateDomainCommand, Result>.HandleAsync(UpdateDomainCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            Domain? domain = await _repository.GetByIdAsync(command.Id, cancellationToken);
            if (domain is null)
                return Result.Failure($"Could not find domain {command.Id}");

            domain.Rename(command.Name);
            domain.ChangeAccountId(command.AccountId);
            domain.ChangeZoneId(command.ZoneId);

            await _repository.UpdateAsync(domain, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception exception)
        {
            return Result.Failure(exception.Message);
        }
    }
}