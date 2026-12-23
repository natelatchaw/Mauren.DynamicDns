using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="UpdateDomainCommand" /> by loading and updating an existing <see cref="Domain" /> entity.
/// </summary>
internal sealed class UpdateDomainCommandHandler : ICommandHandler<UpdateDomainCommand>
{
    /// <summary>
    ///     The query port used to verify referenced provider accounts exist.
    /// </summary>
    private readonly IProviderAccountQueries _accountQueries;

    /// <summary>
    ///     The query port used to check for duplicate domain names.
    /// </summary>
    private readonly IDomainQueries _domainQueries;

    /// <summary>
    ///     The repository used to load and update domain entities.
    /// </summary>
    private readonly IDomainRepository _domainRepository;

    /// <summary>
    ///     The unit of work used to commit changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="UpdateDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="domainRepository">The repository used to load and update domain entities.</param>
    /// <param name="domainQueries">The query port used to check for duplicate domain names.</param>
    /// <param name="accountQueries">The query port used to verify provider account existence.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    public UpdateDomainCommandHandler(
        IDomainRepository domainRepository,
        IDomainQueries domainQueries,
        IProviderAccountQueries accountQueries,
        IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(domainRepository);
        ArgumentNullException.ThrowIfNull(domainQueries);
        ArgumentNullException.ThrowIfNull(accountQueries);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _domainRepository = domainRepository;
        _domainQueries = domainQueries;
        _accountQueries = accountQueries;
        _unitOfWork = unitOfWork;
    }

    /// <inheritdoc />
    public async Task<Result> HandleAsync(UpdateDomainCommand command,
        CancellationToken cancellationToken = default)
    {
        Domain? domain = await _domainRepository
            .GetByIdAsync(command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (domain is null)
        {
            Error error = Error.NotFound("Domain.NotFound", $"Domain '{command.Name}' was not found");
            return Result.Failure(error);
        }

        Boolean accountExists = await _accountQueries
            .ExistsAsync(command.AccountId, cancellationToken)
            .ConfigureAwait(false);
        if (!accountExists)
        {
            Error error = Error.NotFound("ProviderAccount.NotFound",
                $"Provider account '{command.AccountId}' was not found");
            return Result.Failure(error);
        }

        domain.Rename(command.Name);
        Boolean duplicateExists = await _domainQueries
            .ExistsByNameAsync(domain.Name, command.Id, cancellationToken)
            .ConfigureAwait(false);
        if (duplicateExists)
        {
            Error error = Error.Conflict("Domain.DuplicateName",
                $"A domain named '{domain.Name}' already exists");
            return Result.Failure(error);
        }

        domain.ChangeAccountId(command.AccountId);
        domain.ChangeZoneId(command.ZoneId);

        await _domainRepository
            .UpdateAsync(domain, cancellationToken)
            .ConfigureAwait(false);
        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
        return Result.Success();
    }
}
