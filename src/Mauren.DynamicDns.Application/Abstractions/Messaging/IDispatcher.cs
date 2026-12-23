namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Provides a mechanism to dispatch commands and queries to their corresponding handlers
///     without coupling the caller to the specific handler implementation.
/// </summary>
public interface IDispatcher
{
    /// <summary>
    ///     Asynchronously dispatches a command to its registered <see cref="ICommandHandler{TCommand}" />.
    /// </summary>
    /// <typeparam name="TCommand">The type of command being dispatched.</typeparam>
    /// <param name="command">The <typeparamref name="TCommand" /> instance to dispatch.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while locating or executing the handler.</param>
    /// <returns>A <see cref="Task{TResult}" /> representing the <see cref="Result" /> of the command execution.</returns>
    Task<Result> DispatchAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand;

    /// <summary>
    ///     Asynchronously dispatches a command to its registered <see cref="ICommandHandler{TCommand, TResult}" />
    ///     and returns the wrapped <see cref="Result{T}" /> containing the produced <typeparamref name="TResult" />.
    /// </summary>
    /// <typeparam name="TResult">The expected value type wrapped in the <see cref="Result{T}" /> produced by the command handler.</typeparam>
    /// <param name="command">The command instance to dispatch.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while locating or executing the handler.</param>
    /// <returns>A <see cref="Task{TResult}" /> containing the <see cref="Result{T}" /> of the command execution.</returns>
    Task<Result<TResult>> DispatchAsync<TResult>(ICommand<TResult> command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Asynchronously dispatches a query to its registered <see cref="IQueryHandler{TQuery, TResult}" />
    ///     and returns the wrapped <see cref="Result{T}" /> containing the computed <typeparamref name="TResult" />.
    /// </summary>
    /// <typeparam name="TResult">The expected value type wrapped in the <see cref="Result{T}" /> produced by the query handler.</typeparam>
    /// <param name="query">The query instance to dispatch.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while locating or executing the handler.</param>
    /// <returns>A <see cref="Task{TResult}" /> containing the <see cref="Result{T}" /> of the query execution.</returns>
    Task<Result<TResult>> DispatchAsync<TResult>(IQuery<TResult> query,
        CancellationToken cancellationToken = default);
}
