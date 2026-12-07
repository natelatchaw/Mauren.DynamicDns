using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="GetProviderAccountSummariesQuery" /> by loading provider account summaries from persistence.
/// </summary>
public class GetProviderAccountSummariesQueryHandler : IQueryHandler<GetProviderAccountSummariesQuery,
    Result<IReadOnlyCollection<ProviderAccountSummary>>>
{
    /// <summary>
    ///     The repository used to query provider account summaries.
    /// </summary>
    private readonly IProviderAccountRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetProviderAccountSummariesQueryHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to query provider account summaries.</param>
    public GetProviderAccountSummariesQueryHandler(IProviderAccountRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result<IReadOnlyCollection<ProviderAccountSummary>>>
        IQueryHandler<GetProviderAccountSummariesQuery, Result<IReadOnlyCollection<ProviderAccountSummary>>>.
        HandleAsync(GetProviderAccountSummariesQuery query, CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyCollection<ProviderAccountSummary>
                results = await _repository.GetSummariesAsync(cancellationToken);
            return Result<IReadOnlyCollection<ProviderAccountSummary>>.Success(results);
        }
        catch (Exception exception)
        {
            return Result<IReadOnlyCollection<ProviderAccountSummary>>.Failure(exception.Message);
        }
    }
}