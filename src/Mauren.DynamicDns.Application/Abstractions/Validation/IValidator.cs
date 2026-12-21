namespace Mauren.DynamicDns.Application.Abstractions.Validation;

/// <summary>
///     Defines a contract for validating requests (commands or queries) before they
///     are processed by a handler.
/// </summary>
/// <typeparam name="TRequest">The type of the request being validated. This type parameter is contravariant.</typeparam>
public interface IValidator<in TRequest>
{
    /// <summary>
    ///     Validates the specified <paramref name="request" /> and returns any resulting <see cref="ValidationError" /> instances.
    /// </summary>
    /// <param name="request">The request instance to evaluate against validation rules.</param>
    /// <param name="cancellationToken">A token used to cancel validation.</param>
    /// <returns>
    ///     An <see cref="IEnumerable{T}" /> containing <see cref="ValidationError" /> instances.
    ///     An empty collection indicates that validation passed successfully.
    /// </returns>
    ValueTask<IReadOnlyList<ValidationError>> ValidateAsync(TRequest request,
        CancellationToken cancellationToken = default);
}
