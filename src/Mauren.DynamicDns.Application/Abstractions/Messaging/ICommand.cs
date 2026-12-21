namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Marker interface for an application command that produces a <see cref="Result" /> without a return value.
/// </summary>
public interface ICommand;

/// <summary>
///     Marker interface for an application command that produces a <see cref="Result{T}" /> carrying
///     <typeparamref name="TResult" />.
/// </summary>
/// <typeparam name="TResult">The type of value produced when the command succeeds.</typeparam>
public interface ICommand<TResult>;
