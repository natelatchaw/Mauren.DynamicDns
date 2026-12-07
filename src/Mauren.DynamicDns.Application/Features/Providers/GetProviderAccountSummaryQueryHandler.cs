using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Persistence;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Handles <see cref="GetProviderAccountSummaryQuery" /> by loading a single provider account summary from persistence.
/// </summary>
public class
    GetProviderAccountSummaryQueryHandler : IQueryHandler<GetProviderAccountSummaryQuery,
    Result<ProviderAccountSummary>>
{
    /// <summary>
    ///     The repository used to query provider account summaries.
    /// </summary>
    private readonly IProviderAccountRepository _repository;

    /// <summary>
    ///     Initializes a new instance of the <see cref="GetProviderAccountSummaryQueryHandler" /> class.
    /// </summary>
    /// <param name="repository">The repository used to query provider account summaries.</param>
    public GetProviderAccountSummaryQueryHandler(IProviderAccountRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    async ValueTask<Result<ProviderAccountSummary>>
        IQueryHandler<GetProviderAccountSummaryQuery, Result<ProviderAccountSummary>>.HandleAsync(
            GetProviderAccountSummaryQuery query, CancellationToken cancellationToken)
    {
        try
        {
            ProviderAccountSummary? result = await _repository.GetSummaryAsync(query.Id, cancellationToken);
            return result switch
            {
                not null => Result<ProviderAccountSummary>.Success(result),
                null => Result<ProviderAccountSummary>.Failure("Provider Account not found"),
            };
        }
        catch (Exception exception)
        {
            return Result<ProviderAccountSummary>.Failure(exception.Message);
        }
    }
}