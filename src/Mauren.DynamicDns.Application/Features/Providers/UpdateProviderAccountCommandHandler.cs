using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="UpdateProviderAccountCommand" /> by renaming and optionally rotating credentials for an existing
///     <see cref="ProviderAccount" />.
/// </summary>
internal sealed class UpdateProviderAccountCommandHandler : ICommandHandler<UpdateProviderAccountCommand>
{
    /// <summary>
    ///     The query port used to check for duplicate provider account names.
    /// </summary>
    private readonly IProviderAccountQueries _accountQueries;

    /// <summary>
    ///     The repository used to load and update provider account aggregates.
    /// </summary>
    private readonly IProviderAccountRepository _accountRepository;

    /// <summary>
    ///     The unit of work used to commit changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="UpdateProviderAccountCommandHandler" /> class.
    /// </summary>
    /// <param name="accountRepository">The repository used to load and update provider account aggregates.</param>
    /// <param name="accountQueries">The query port used to check for duplicate account names.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="accountRepository" />, <paramref name="accountQueries" />, or <paramref name="unitOfWork" /> is
    ///     <see langword="null" />.
    /// </exception>
    public UpdateProviderAccountCommandHandler(IProviderAccountRepository accountRepository,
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
    async Task<Result> ICommandHandler<UpdateProviderAccountCommand>.HandleAsync(UpdateProviderAccountCommand command,
        CancellationToken cancellationToken)
    {
        ProviderAccount? account = await _accountRepository
            .GetByIdAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (account is null)
        {
            Error error = Error.NotFound("ProviderAccount.NotFound", $"Provider account '{command.Id}' was not found");
            return Result.Failure(error);
        }

        Boolean isNameTaken = await _accountQueries
            .ExistsByNameAsync(command.Name, excludeId: command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (isNameTaken)
        {
            Error error = Error.Conflict("ProviderAccount.DuplicateName",
                $"A provider account named '{command.Name}' already exists");
            return Result.Failure(error);
        }

        account.Rename(command.Name);
        if (command.ProviderCredential is not null)
        {
            account.RotateCredential(command.ProviderCredential);
        }

        await _accountRepository
            .UpdateAsync(account, cancellationToken)
            .ConfigureAwait(false);
        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
        return Result.Success();
    }
}
