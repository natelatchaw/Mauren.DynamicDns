namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Provides a mechanism to dispatch commands and queries to their corresponding handlers
///     without coupling the caller to the specific handler implementation.
/// </summary>
public interface IDispatcher
{
    /// <summary>
    ///     Asynchronously dispatches a command to its registered <see cref="ICommandHandler{TCommand, TResult}" />.
    /// </summary>
    /// <typeparam name="TCommand">The non-nullable type of command being dispatched.</typeparam>
    /// <param name="command">The <typeparamref name="TCommand" /> instance to dispatch.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while locating or executing the handler.</param>
    /// <returns>A <see cref="ValueTask{TResult}" /> representing the <see cref="Result" /> of the command execution.</returns>
    ValueTask<Result> DispatchAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : notnull;

    /// <summary>
    ///     Asynchronously dispatches a query to its registered <see cref="IQueryHandler{TQuery, TResult}" />
    ///     and returns the wrapped <see cref="Result{T}" /> containing the computed <typeparamref name="TResult" />.
    /// </summary>
    /// <typeparam name="TQuery">The non-nullable type of query being dispatched.</typeparam>
    /// <typeparam name="TResult">The expected value type wrapped in the <see cref="Result{T}" /> produced by the query handler.</typeparam>
    /// <param name="query">The <typeparamref name="TQuery" /> instance to dispatch.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while locating or executing the handler.</param>
    /// <returns>A <see cref="ValueTask{TResult}" /> containing the <see cref="Result{T}" /> of the query execution.</returns>
    ValueTask<Result<TResult>> DispatchAsync<TQuery, TResult>(TQuery query,
        CancellationToken cancellationToken = default)
        where TQuery : notnull;
}