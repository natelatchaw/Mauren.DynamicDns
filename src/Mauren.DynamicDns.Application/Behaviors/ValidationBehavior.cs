using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Validation;

namespace Mauren.DynamicDns.Application.Behaviors;

/// <summary>
///     A pipeline behavior that intercepts <typeparamref name="TRequest" /> instances to perform validation
///     before they reach their designated handler.
/// </summary>
/// <typeparam name="TRequest">The non-nullable type of request being processed.</typeparam>
/// <typeparam name="TResult">The expected return type produced by the request handler pipeline.</typeparam>
internal sealed class ValidationBehavior<TRequest, TResult> : IPipelineBehavior<TRequest, TResult>
    where TRequest : notnull
{
    /// <summary>
    ///     The collection of <see cref="IValidator{TRequest}" /> instances registered for <typeparamref name="TRequest" />.
    /// </summary>
    private readonly IValidator<TRequest>[] _validators;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ValidationBehavior{TRequest, TResult}" /> class.
    /// </summary>
    /// <param name="validators">A collection of <see cref="IValidator{TRequest}" /> instances registered for <typeparamref name="TRequest" />.</param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = [.. validators];
    }

    /// <inheritdoc />
    public async Task<TResult> HandleAsync(TRequest request,
        RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        // If no validators are registered for this request
        if (_validators.Length == 0)
        {
            // Continue the pipeline
            return await next(cancellationToken)
                .ConfigureAwait(false);
        }

        List<ValidationError> validationErrors = [];
        // Iterate over the collection of validators
        foreach (IValidator<TRequest> validator in _validators)
        {
            // Validate the request
            IReadOnlyList<ValidationError> errors = await validator
                .ValidateAsync(request, cancellationToken)
                .ConfigureAwait(false);
            // Store the validation errors
            validationErrors.AddRange(errors);
        }

        // If validation errors occurred
        if (validationErrors.Count > 0)
        {
            Error error = Error.Validation("Validation.Failed", validationErrors[0].ErrorMessage, validationErrors);
            return ResultFailureFactory<TResult>.Create(error);
        }

        // Continue the pipeline
        return await next(cancellationToken)
            .ConfigureAwait(false);
    }
}
