using System.Diagnostics.CodeAnalysis;

namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Represents the outcome of an application operation, indicating success or carrying an <see cref="Messaging.Error" /> on failure.
/// </summary>
public class Result
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Result" /> class.
    /// </summary>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="error">The <see cref="Messaging.Error" /> when the operation failed, or <see langword="null" /> on success.</param>
    /// <exception cref="ArgumentException"><paramref name="isSuccess" /> is <see langword="true" /> and <paramref name="error" /> is not <see langword="null" />.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="isSuccess" /> is <see langword="false" /> and <paramref name="error" /> is <see langword="null" />.</exception>
    protected Result(Boolean isSuccess, Error? error)
    {
        IsSuccess = isSuccess switch
        {
            true when error is not null => throw new ArgumentException("A successful result cannot carry an error",
                nameof(error)),
            false when error is null => throw new ArgumentNullException(nameof(error),
                "A failed result must carry an error"),
            _ => isSuccess,
        };
        Error = error;
    }

    /// <summary>
    ///     Indicates whether the operation succeeded.
    /// </summary>
    public Boolean IsSuccess { get; }

    /// <summary>
    ///     The <see cref="Messaging.Error" /> describing why the operation failed, or <see langword="null" /> when <see cref="IsSuccess" /> is <see langword="true" />.
    /// </summary>
    public Error? Error { get; }

    /// <summary>
    ///     Indicates whether the operation failed.
    /// </summary>
    public Boolean IsFailure => !IsSuccess;

    /// <summary>
    ///     Creates a successful <see cref="Result" />.
    /// </summary>
    /// <returns>A <see cref="Result" /> representing success.</returns>
    public static Result Success() => new Result(true, null);

    /// <summary>
    ///     Creates a failed <see cref="Result" /> with the specified <paramref name="error" />.
    /// </summary>
    /// <param name="error">The <see cref="Messaging.Error" /> describing the failure.</param>
    /// <returns>A <see cref="Result" /> representing failure.</returns>
    public static Result Failure(Error error) => new Result(false, error);

    /// <summary>
    ///     Creates a successful <see cref="Result{T}" /> carrying the specified <paramref name="value" />.
    /// </summary>
    /// <typeparam name="T">The type of value produced by the operation.</typeparam>
    /// <param name="value">The value produced by the operation.</param>
    /// <returns>A successful <see cref="Result{T}" />.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value" /> is <see langword="null" />.</exception>
    public static Result<T> Success<T>(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(value, true, null);
    }

    /// <summary>
    ///     Creates a failed <see cref="Result{T}" /> with the specified <paramref name="error" />.
    /// </summary>
    /// <typeparam name="T">The type of value that would have been produced on success.</typeparam>
    /// <param name="error">The <see cref="Messaging.Error" /> describing the failure.</param>
    /// <returns>A failed <see cref="Result{T}" />.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="error" /> is <see langword="null" />.</exception>
    public static Result<T> Failure<T>(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(default, false, error);
    }
}

/// <summary>
///     Represents the outcome of an application operation that produces a value of type <typeparamref name="T" /> on success.
/// </summary>
/// <typeparam name="T">The type of value returned when the operation succeeds.</typeparam>
public class Result<T> : Result
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Result{T}" /> class.
    /// </summary>
    /// <param name="value">The result value when successful, or <see langword="default" /> on failure.</param>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="error">The <see cref="Messaging.Error" /> when the operation failed, or <see langword="null" /> on success.</param>
    internal Result(T? value, Boolean isSuccess, Error? error) : base(isSuccess, error)
    {
        Value = value;
    }

    /// <summary>
    ///     The value produced by the operation when <see cref="Result.IsSuccess" /> is <see langword="true" />, or the default value on failure.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    ///     Attempts to retrieve the result value when the operation succeeded.
    /// </summary>
    /// <param name="value">
    ///     When this method returns <see langword="true" />, contains the produced value; otherwise, contains the default value of <typeparamref name="T" />.
    /// </param>
    /// <returns><see langword="true" /> if the operation succeeded; otherwise, <see langword="false" />.</returns>
    public Boolean TryGetValue([NotNullWhen(true)] out T? value)
    {
        if (IsSuccess && Value is not null)
        {
            value = Value;
            return true;
        }

        value = default;
        return false;
    }
}
