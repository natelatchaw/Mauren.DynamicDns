namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Defines a contract for handling a specific type of application command.
/// </summary>
/// <typeparam name="TCommand">The type of command to be processed. This type parameter is contravariant.</typeparam>
/// <typeparam name="TResult">The type of <see cref="Result" /> produced by handling the command.</typeparam>
internal interface ICommandHandler<in TCommand, TResult> where TResult : Result
{
    /// <summary>
    ///     Asynchronously processes the specified <paramref name="command" />.
    /// </summary>
    /// <param name="command">The command instance containing the parameters or payload required for execution.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests while executing the handler.</param>
    /// <returns>A <see cref="ValueTask{TResult}" /> containing the <typeparamref name="TResult" /> of handling the command.</returns>
    ValueTask<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}