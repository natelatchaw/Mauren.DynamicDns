namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Marker interface for an application query that produces a <see cref="Result{T}" /> carrying
///     <typeparamref name="TResult" />.
/// </summary>
/// <typeparam name="TResult">The type of value produced when the query succeeds.</typeparam>
public interface IQuery<TResult>;
