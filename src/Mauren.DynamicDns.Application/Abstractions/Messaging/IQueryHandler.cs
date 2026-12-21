namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Defines a contract for handling a specific type of application query.
/// </summary>
/// <typeparam name="TQuery">The type of query to be processed. This type parameter is contravariant.</typeparam>
/// <typeparam name="TResult">The type of value produced when the query succeeds.</typeparam>
public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
{
    /// <summary>
    ///     Asynchronously processes the specified <paramref name="query" />.
    /// </summary>
    /// <param name="query">The query instance containing the parameters or payload required for execution.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests during execution.</param>
    /// <returns>A <see cref="Task{TResult}" /> containing the <see cref="Result{T}" /> of handling the query.</returns>
    Task<Result<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
