using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="GetDomainSummariesQuery" /> by loading all domain summary projections from persistence.
/// </summary>
internal sealed class
    GetDomainSummariesQueryHandler : IQueryHandler<GetDomainSummariesQuery, IReadOnlyCollection<DomainSummary>>
{
    /// <summary>
    ///     The query port used to query domain summaries.
    /// </summary>
    private readonly IDomainQueries _domainQueries;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetDomainSummariesQueryHandler" /> class.
    /// </summary>
    /// <param name="domainQueries">The query port used to query domain summaries.</param>
    public GetDomainSummariesQueryHandler(IDomainQueries domainQueries)
    {
        _domainQueries = domainQueries;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyCollection<DomainSummary>>> HandleAsync(
        GetDomainSummariesQuery query, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<DomainSummary> results = await _domainQueries
            .GetSummariesAsync(cancellationToken)
            .ConfigureAwait(false);
        return Result.Success(results);
    }
}
