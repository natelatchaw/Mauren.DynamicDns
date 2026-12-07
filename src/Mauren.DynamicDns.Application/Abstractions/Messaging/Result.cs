using System.Diagnostics.CodeAnalysis;

namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Represents the outcome of an application operation, indicating success or carrying an error message on failure.
/// </summary>
public class Result
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Result" /> class.
    /// </summary>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="error">The error message when the operation failed, or <see langword="null" /> on success.</param>
    protected Result(Boolean isSuccess, String? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    ///     Indicates whether the operation succeeded.
    /// </summary>
    public Boolean IsSuccess { get; set; }

    /// <summary>
    ///     The error message describing why the operation failed, or <see langword="null" /> when <see cref="IsSuccess" /> is <see langword="true" />.
    /// </summary>
    public String? Error { get; set; }

    /// <summary>
    ///     Creates a successful <see cref="Result" />.
    /// </summary>
    /// <returns>A <see cref="Result" /> representing success.</returns>
    public static Result Success() => new Result(true, null);

    /// <summary>
    ///     Creates a failed <see cref="Result" /> with the specified error message.
    /// </summary>
    /// <param name="error">The error message describing the failure.</param>
    /// <returns>A <see cref="Result" /> representing failure.</returns>
    public static Result Failure(String error) => new Result(false, error);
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
    /// <param name="error">The error message when the operation failed, or <see langword="null" /> on success.</param>
    protected Result(T? value, Boolean isSuccess, String? error) : base(isSuccess, error)
    {
        Value = value;
    }

    /// <summary>
    ///     The value produced by the operation when <see cref="Result.IsSuccess" /> is <see langword="true" />, or the default value on failure.
    /// </summary>
    public T? Value { get; set; }

    /// <summary>
    ///     Attempts to retrieve the result value when the operation succeeded.
    /// </summary>
    /// <param name="value">
    ///     When this method returns <see langword="true" />, contains the produced value; otherwise, contains the default value of <typeparamref name="T" />.
    /// </param>
    /// <returns><see langword="true" /> if the operation succeeded; otherwise, <see langword="false" />.</returns>
    public Boolean TryGetValue([NotNullWhen(true)] out T? value)
    {
        value = Value;
        return IsSuccess;
    }

    /// <summary>
    ///     Creates a successful <see cref="Result{T}" /> carrying the specified <paramref name="value" />.
    /// </summary>
    /// <param name="value">The value produced by the operation.</param>
    /// <returns>A successful <see cref="Result{T}" />.</returns>
    public static Result<T> Success(T value) => new Result<T>(value, true, null);

    /// <summary>
    ///     Creates a failed <see cref="Result{T}" /> with the specified error message.
    /// </summary>
    /// <param name="error">The error message describing the failure.</param>
    /// <returns>A failed <see cref="Result{T}" />.</returns>
    public new static Result<T> Failure(String error) => new Result<T>(default, false, error);
}