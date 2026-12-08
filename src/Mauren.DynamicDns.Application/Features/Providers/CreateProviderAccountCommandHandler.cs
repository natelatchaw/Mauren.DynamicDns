using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="CreateProviderAccountCommand" /> by constructing and persisting a new <see cref="ProviderAccount" />.
/// </summary>
public class CreateProviderAccountCommandHandler : ICommandHandler<CreateProviderAccountCommand, Result>
{
    /// <summary>
    ///     The repository used to persist provider accounts.
    /// </summary>
    private readonly IProviderAccountRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CreateProviderAccountCommandHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to persist provider accounts.</param>
    public CreateProviderAccountCommandHandler(IProviderAccountRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result> ICommandHandler<CreateProviderAccountCommand, Result>.HandleAsync(
        CreateProviderAccountCommand command, CancellationToken cancellationToken)
    {
        try
        {
            ProviderAccount account = new(command.Name, command.ProviderCredential);
            await _repository.CreateAsync(account, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception exception)
        {
            return Result.Failure(exception.Message);
        }
    }
}