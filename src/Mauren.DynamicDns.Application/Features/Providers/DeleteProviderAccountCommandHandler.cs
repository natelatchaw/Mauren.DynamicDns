using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="DeleteProviderAccountCommand" /> by verifying no domains reference the account and deleting it.
/// </summary>
internal sealed class DeleteProviderAccountCommandHandler : ICommandHandler<DeleteProviderAccountCommand>
{
    /// <summary>
    ///     The query port used to check whether domains still reference the provider account.
    /// </summary>
    private readonly IProviderAccountQueries _accountQueries;

    /// <summary>
    ///     The repository used to delete provider account aggregates.
    /// </summary>
    private readonly IProviderAccountRepository _accountRepository;

    /// <summary>
    ///     The unit of work used to commit the deletion.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="DeleteProviderAccountCommandHandler" /> class.
    /// </summary>
    /// <param name="accountRepository">The repository used to delete provider account aggregates.</param>
    /// <param name="accountQueries">The query port used to check dependent domains.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    /// <exception cref="ArgumentNullException">
    ///     <paramref name="accountRepository" />, <paramref name="accountQueries" />, or <paramref name="unitOfWork" /> is
    ///     <see langword="null" />.
    /// </exception>
    public DeleteProviderAccountCommandHandler(IProviderAccountRepository accountRepository,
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
    async Task<Result> ICommandHandler<DeleteProviderAccountCommand>.HandleAsync(DeleteProviderAccountCommand command,
        CancellationToken cancellationToken)
    {
        Boolean hasDomains = await _accountQueries
            .AnyForAccountAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (hasDomains)
        {
            Error error = Error.Conflict("ProviderAccount.InUse",
                "Cannot delete a provider account that still has configured domains.");
            return Result.Failure(error);
        }

        Boolean wasDeleted = await _accountRepository
            .DeleteAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (!wasDeleted)
        {
            Error error = Error.NotFound("ProviderAccount.NotFound", $"Provider account '{command.Id}' was not found");
            return Result.Failure(error);
        }

        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
        return Result.Success();
    }
}
