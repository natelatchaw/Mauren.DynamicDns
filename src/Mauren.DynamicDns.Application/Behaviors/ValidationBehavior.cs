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
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ValidationBehavior{TRequest, TResult}" /> class.
    /// </summary>
    /// <param name="validators">A collection of <see cref="IValidator{TRequest}" /> instances registered for <typeparamref name="TRequest" />.</param>
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    /// <inheritdoc />
    async ValueTask<TResult> IPipelineBehavior<TRequest, TResult>.HandleAsync(TRequest request,
        RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        // If no validators are registered for this request
        if (_validators.Any() is false)
        {
            // Continue the pipeline
            return await next();
        }

        // Get a collection of validation errors from the collection of validators
        List<ValidationError> errors = _validators
            // Select each validator's collection of validation errors
            .SelectMany((IValidator<TRequest> validator) => validator.Validate(request))
            // Output to a list
            .ToList();

        // If validation errors occurred
        if (errors.Count != 0)
        {
            // Throw a validation exception
            throw new ValidationException(errors);
        }

        // Continue the pipeline
        return await next();
    }
}