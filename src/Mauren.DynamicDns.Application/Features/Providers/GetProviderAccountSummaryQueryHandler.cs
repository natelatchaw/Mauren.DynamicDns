using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="GetProviderAccountSummaryQuery" /> by loading a single provider account summary from persistence.
/// </summary>
internal sealed class
    GetProviderAccountSummaryQueryHandler : IQueryHandler<GetProviderAccountSummaryQuery,
    ProviderAccountSummary>
{
    /// <summary>
    ///     The query port used to query provider account summaries.
    /// </summary>
    private readonly IProviderAccountQueries _accountQueries;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetProviderAccountSummaryQueryHandler" /> class.
    /// </summary>
    /// <param name="accountQueries">The query port used to query provider account summaries.</param>
    public GetProviderAccountSummaryQueryHandler(IProviderAccountQueries accountQueries)
    {
        _accountQueries = accountQueries;
    }

    /// <inheritdoc />
    public async Task<Result<ProviderAccountSummary>>
        HandleAsync(
            GetProviderAccountSummaryQuery query, CancellationToken cancellationToken = default)
    {
        ProviderAccountSummary? result = await _accountQueries
            .GetSummaryAsync(query.Id, cancellationToken)
            .ConfigureAwait(false);
        if (result is null)
        {
            Error error = Error.NotFound("Provider.NotFound", $"Provider '{query.Id}' was not found'");
            return Result.Failure<ProviderAccountSummary>(error);
        }

        return Result.Success(result);
    }
}
