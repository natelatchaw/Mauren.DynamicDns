using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="GetDomainSummaryQuery" /> by loading a single domain summary projection from persistence.
/// </summary>
public class GetDomainSummaryQueryHandler : IQueryHandler<GetDomainSummaryQuery, Result<DomainSummary>>
{
    /// <summary>
    ///     The repository used to query domain summaries.
    /// </summary>
    private readonly IDomainRepository _domainRepository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetDomainSummaryQueryHandler" /> class.
    /// </summary>
    /// <param name="domainRepository">The repository used to query domain summaries.</param>
    public GetDomainSummaryQueryHandler(IDomainRepository domainRepository)
    {
        _domainRepository = domainRepository;
    }

    /// <inheritdoc />
    async ValueTask<Result<DomainSummary>> IQueryHandler<GetDomainSummaryQuery, Result<DomainSummary>>.HandleAsync(
        GetDomainSummaryQuery query, CancellationToken cancellationToken)
    {
        try
        {
            DomainSummary? result = await _domainRepository.GetSummaryAsync(query.Id, cancellationToken);
            return result switch
            {
                not null => Result<DomainSummary>.Success(result),
                null => Result<DomainSummary>.Failure("Domain not found"),
            };
        }
        catch (Exception exception)
        {
            return Result<DomainSummary>.Failure(exception.Message);
        }
    }
}