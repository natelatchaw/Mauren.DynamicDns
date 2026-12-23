using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Handles <see cref="GetDomainSummaryQuery" /> by loading a single domain summary projection from persistence.
/// </summary>
internal sealed class GetDomainSummaryQueryHandler : IQueryHandler<GetDomainSummaryQuery, DomainSummary>
{
    /// <summary>
    ///     The query port used to query domain summaries.
    /// </summary>
    private readonly IDomainQueries _domainQueries;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetDomainSummaryQueryHandler" /> class.
    /// </summary>
    /// <param name="domainQueries">The query port used to query domain summaries.</param>
    public GetDomainSummaryQueryHandler(IDomainQueries domainQueries)
    {
        _domainQueries = domainQueries;
    }

    /// <inheritdoc />
    public async Task<Result<DomainSummary>> HandleAsync(
        GetDomainSummaryQuery query, CancellationToken cancellationToken = default)
    {
        DomainSummary? result = await _domainQueries
            .GetSummaryAsync(query.Id, cancellationToken)
            .ConfigureAwait(false);
        if (result is null)
        {
            Error error = Error.NotFound("Domain.NotFound", $"Domain '{query.Id}' was not found");
            return Result.Failure<DomainSummary>(error);
        }

        return Result.Success(result);
    }
}
