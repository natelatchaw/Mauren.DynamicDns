using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="GetProviderAccountSummariesQuery" /> by loading provider account summaries from persistence.
/// </summary>
internal sealed class GetProviderAccountSummariesQueryHandler : IQueryHandler<GetProviderAccountSummariesQuery,
    IReadOnlyCollection<ProviderAccountSummary>>
{
    /// <summary>
    ///     The query port used to query provider account summaries.
    /// </summary>
    private readonly IProviderAccountQueries _accountQueries;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetProviderAccountSummariesQueryHandler" /> class.
    /// </summary>
    /// <param name="accountQueries">The query port used to query provider account summaries.</param>
    public GetProviderAccountSummariesQueryHandler(IProviderAccountQueries accountQueries)
    {
        _accountQueries = accountQueries;
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyCollection<ProviderAccountSummary>>>
        HandleAsync(GetProviderAccountSummariesQuery query, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<ProviderAccountSummary> results = await _accountQueries
            .GetSummariesAsync(cancellationToken)
            .ConfigureAwait(false);
        return Result.Success(results);
    }
}
