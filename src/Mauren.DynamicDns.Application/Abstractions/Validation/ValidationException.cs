namespace Mauren.DynamicDns.Application.Abstractions.Validation;

/// <summary>
///     An <see cref="AggregateException" /> representing one or more validation failures.
/// </summary>
public class ValidationException : AggregateException
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ValidationException" /> class from the provided collection
    ///     of <see cref="ValidationError" /> instances.
    /// </summary>
    /// <param name="errors">A collection of <see cref="ValidationError" /> instances.</param>
    public ValidationException(params IEnumerable<ValidationError> errors) : base(Convert(errors))
    {
        Errors = errors;
    }

    /// <summary>
    ///     The collection of validation errors represented by this exception.
    /// </summary>
    public IEnumerable<ValidationError> Errors { get; }

    /// <summary>
    ///     Converts a collection of <see cref="ValidationError" /> instances into a collection of <see cref="Exception" /> instances.
    /// </summary>
    /// <param name="errors">A collection of <see cref="ValidationError" /> instances.</param>
    /// <returns>A collection of <see cref="Exception" /> instances created from each error message.</returns>
    private static IEnumerable<Exception> Convert(IEnumerable<ValidationError> errors) => errors
        .Select((ValidationError error) => new Exception(error.ErrorMessage));
}