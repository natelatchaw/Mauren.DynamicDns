using System.Reflection;
using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Behaviors;

/// <summary>
///     Creates failed <see cref="Result" /> or <see cref="Result{T}" /> instances for generic pipeline behaviors.
/// </summary>
/// <typeparam name="TResult">The pipeline result type (<see cref="Result" /> or <see cref="Result{T}" />).</typeparam>
internal static class ResultFailureFactory<TResult>
{
    /// <summary>
    ///     Cached delegate that constructs a failed <typeparamref name="TResult" /> from an <see cref="Error" />.
    /// </summary>
    private static readonly Func<Error, TResult> Factory = BuildFactory();

    /// <summary>
    ///     Creates a failed <typeparamref name="TResult" /> carrying the specified <paramref name="error" />.
    /// </summary>
    /// <param name="error">The error describing the failure.</param>
    /// <returns>A failed <typeparamref name="TResult" /> instance.</returns>
    public static TResult Create(Error error) => Factory.Invoke(error);

    /// <summary>
    ///     Builds the delegate used to instantiate a failed <typeparamref name="TResult" />.
    /// </summary>
    /// <returns>A delegate accepting an <see cref="Error" /> and returning a failed <typeparamref name="TResult" />.</returns>
    private static Func<Error, TResult> BuildFactory()
    {
        if (typeof(TResult) == typeof(Result))
        {
            return (Error error) => (TResult)(Object)Result.Failure(error);
        }

        if (typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(Result<>))
        {
            Type valueType = typeof(TResult).GetGenericArguments()[0];
            MethodInfo failureMethod = typeof(Result)
                .GetMethod(nameof(Result.Failure), 1, [typeof(Error)])!
                .MakeGenericMethod(valueType);

            return failureMethod.CreateDelegate<Func<Error, TResult>>();
        }

        throw new InvalidOperationException(
            $"{nameof(ResultFailureFactory<>)} only supports {nameof(Result)} or {nameof(Result<>)} return types, not '{typeof(TResult).Name}'");
    }
}
