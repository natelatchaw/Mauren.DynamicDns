using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="GetDomainSummariesQuery" /> by loading all domain summary projections from persistence.
/// </summary>
public class
    GetDomainSummariesQueryHandler : IQueryHandler<GetDomainSummariesQuery, Result<IReadOnlyCollection<DomainSummary>>>
{
    /// <summary>
    ///     The repository used to query domain summaries.
    /// </summary>
    private readonly IDomainRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetDomainSummariesQueryHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to query domain summaries.</param>
    public GetDomainSummariesQueryHandler(IDomainRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result<IReadOnlyCollection<DomainSummary>>>
        IQueryHandler<GetDomainSummariesQuery, Result<IReadOnlyCollection<DomainSummary>>>.HandleAsync(
            GetDomainSummariesQuery query, CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyCollection<DomainSummary> results = await _repository.GetSummariesAsync(cancellationToken);
            return Result<IReadOnlyCollection<DomainSummary>>.Success(results);
        }
        catch (Exception exception)
        {
            return Result<IReadOnlyCollection<DomainSummary>>.Failure(exception.Message);
        }
    }
}