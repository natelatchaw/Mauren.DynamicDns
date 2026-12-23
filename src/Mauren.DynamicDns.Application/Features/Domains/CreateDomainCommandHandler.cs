using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="CreateDomainCommand" /> by creating and persisting a new <see cref="Domain" /> entity.
/// </summary>
internal sealed class CreateDomainCommandHandler : ICommandHandler<CreateDomainCommand, Guid>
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
    ///     The repository used to persist new domain entities.
    /// </summary>
    private readonly IDomainRepository _domainRepository;

    /// <summary>
    ///     The unit of work used to commit changes.
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CreateDomainCommandHandler" /> class.
    /// </summary>
    /// <param name="domainRepository">The repository used to persist domain entities.</param>
    /// <param name="domainQueries">The query port used to check for duplicate domain names.</param>
    /// <param name="accountQueries">The query port used to verify provider account existence.</param>
    /// <param name="unitOfWork">The unit of work used to commit changes.</param>
    public CreateDomainCommandHandler(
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
    public async Task<Result<Guid>> HandleAsync(CreateDomainCommand command,
        CancellationToken cancellationToken = default)
    {
        Boolean accountExists = await _accountQueries
            .ExistsAsync(command.AccountId, cancellationToken)
            .ConfigureAwait(false);
        if (!accountExists)
        {
            Error error = Error.NotFound("ProviderAccount.NotFound",
                $"Provider account '{command.AccountId}' was not found");
            return Result.Failure<Guid>(error);
        }

        Domain domain = new(command.Name, command.AccountId, command.ZoneId);
        Boolean duplicateExists = await _domainQueries
            .ExistsByNameAsync(domain.Name, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        if (duplicateExists)
        {
            Error error = Error.Conflict("Domain.DuplicateName",
                $"A domain named '{domain.Name}' already exists");
            return Result.Failure<Guid>(error);
        }

        _domainRepository.Add(domain);
        await _unitOfWork
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
        return Result.Success(domain.Id);
    }
}
