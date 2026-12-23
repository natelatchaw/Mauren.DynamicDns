using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="CreateProviderAccountCommand" /> by constructing and persisting a new <see cref="ProviderAccount" />.
/// </summary>
internal sealed class CreateProviderAccountCommandHandler : ICommandHandler<CreateProviderAccountCommand, Guid>
{
    /// <summary>
    ///     The query port used to check for duplicate provider account names.
    /// </summary>
    private readonly IProviderAccountQueries _accountQueries;

    /// <summary>
    ///     The repository used to persist provider accounts.
    /// </summary>
    private readonly IProviderAccountRepository _accountRepository;

    /// <summary>
    ///     The unit of work used to commit changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CreateProviderAccountCommandHandler" /> class.
    /// </summary>
    /// <param name="accountRepository">The repository used to persist provider accounts.</param>
    /// <param name="accountQueries">The query port used to check for duplicate account names.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    public CreateProviderAccountCommandHandler(
        IProviderAccountRepository accountRepository,
        IProviderAccountQueries accountQueries,
        IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(accountRepository);
        ArgumentNullException.ThrowIfNull(accountQueries);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _accountRepository = accountRepository;
        _accountQueries = accountQueries;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result<Guid>> HandleAsync(
        CreateProviderAccountCommand command, CancellationToken cancellationToken = default)
    {
        Boolean duplicateExists = await _accountQueries
            .ExistsByNameAsync(command.Name, Guid.Empty, cancellationToken)
            .ConfigureAwait(false);
        if (duplicateExists)
        {
            Error error = Error.Conflict("ProviderAccount.DuplicateName",
                $"A provider account named '{command.Name}' already exists");
            return Result.Failure<Guid>(error);
        }

        ProviderAccount account = new(command.Name, command.ProviderCredential);
        _accountRepository.Add(account);
        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);

        return Result.Success(account.Id);
    }
}
