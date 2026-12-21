namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Defines a contract for handling a command that produces a <see cref="Result" />.
/// </summary>
/// <typeparam name="TCommand">The type of command to be processed. This type parameter is contravariant.</typeparam>
public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    /// <summary>
    ///     Asynchronously processes the specified <paramref name="command" />.
    /// </summary>
    /// <param name="command">The command instance containing the parameters or payload required for execution.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while executing the handler.</param>
    /// <returns>A <see cref="Task{TResult}" /> containing the <see cref="Result" /> of handling the command.</returns>
    Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}

/// <summary>
///     Defines a contract for handling a command that produces a <see cref="Result{T}" /> carrying
///     <typeparamref name="TResult" />.
/// </summary>
/// <typeparam name="TCommand">The type of command to be processed. This type parameter is contravariant.</typeparam>
/// <typeparam name="TResult">The type of value produced when the command succeeds.</typeparam>
public interface ICommandHandler<in TCommand, TResult> where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Asynchronously processes the specified <paramref name="command" />.
    /// </summary>
    /// <param name="command">The command instance containing the parameters or payload required for execution.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while executing the handler.</param>
    /// <returns>A <see cref="Task{TResult}" /> containing the <see cref="Result{T}" /> of handling the command.</returns>
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
