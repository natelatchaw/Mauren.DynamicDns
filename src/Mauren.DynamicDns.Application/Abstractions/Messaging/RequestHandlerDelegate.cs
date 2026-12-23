namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Represents an asynchronous delegate that executes the next behavior in the pipeline,
///     or the final handler if no other behaviors remain.
/// </summary>
/// <typeparam name="TResult">The expected return type produced by the pipeline.</typeparam>
/// <param name="cancellationToken">A <see cref="CancellationToken" /> used to observe cancellation requests.</param>
/// <returns>A <see cref="Task{TResult}" /> containing the result of the execution.</returns>
public delegate Task<TResult> RequestHandlerDelegate<TResult>(CancellationToken cancellationToken);
