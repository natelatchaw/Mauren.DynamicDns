using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Abstractions.Messaging;

/// <summary>
///     Represents a structured application error with a machine-readable code, human-readable message, and category.
/// </summary>
public sealed record Error
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Error" /> record.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <param name="type">The semantic category of the error.</param>
    /// <param name="validationErrors">Optional field-level validation errors.</param>
    private Error(String code, String message, ErrorType type, IReadOnlyList<ValidationError>? validationErrors = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        Code = code;
        Message = message;
        Type = type;
        ValidationErrors = validationErrors ?? [];
    }

    /// <summary>
    ///     Gets the machine-readable error code.
    /// </summary>
    public String Code { get; }

    /// <summary>
    ///     Gets the human-readable error message.
    /// </summary>
    public String Message { get; }

    /// <summary>
    ///     Gets the semantic category of the error.
    /// </summary>
    public ErrorType Type { get; }

    /// <summary>
    ///     Gets the field-level validation errors associated with this error, if any.
    /// </summary>
    public IReadOnlyList<ValidationError> ValidationErrors { get; } = [];

    /// <summary>
    ///     Creates a general failure <see cref="Error" />.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <returns>An <see cref="Error" /> with <see cref="ErrorType.Failure" />.</returns>
    public static Error Failure(String code, String message) => new Error(code, message, ErrorType.Failure);

    /// <summary>
    ///     Creates a validation <see cref="Error" />.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <returns>An <see cref="Error" /> with <see cref="ErrorType.Validation" />.</returns>
    public static Error Validation(String code, String message) => new Error(code, message, ErrorType.Validation);

    /// <summary>
    ///     Creates a not-found <see cref="Error" />.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <returns>An <see cref="Error" /> with <see cref="ErrorType.NotFound" />.</returns>
    public static Error NotFound(String code, String message) => new Error(code, message, ErrorType.NotFound);

    /// <summary>
    ///     Creates a conflict <see cref="Error" />.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <returns>An <see cref="Error" /> with <see cref="ErrorType.Conflict" />.</returns>
    public static Error Conflict(String code, String message) => new Error(code, message, ErrorType.Conflict);

    /// <summary>
    ///     Creates a validation <see cref="Error" /> carrying field-level <see cref="ValidationError" /> details.
    /// </summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The human-readable error message.</param>
    /// <param name="errors">The field-level validation errors.</param>
    /// <returns>An <see cref="Error" /> with <see cref="ErrorType.Validation" />.</returns>
    public static Error Validation(String code, String message, IReadOnlyList<ValidationError> errors) =>
        new Error(code, message, ErrorType.Validation, errors);
}
