using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging;

namespace Mauren.DynamicDns.Application.Behaviors;

/// <summary>
///     Pipeline behavior that lets <see cref="OperationCanceledException" /> propagate while logging unexpected
///     exceptions and returning a sanitized <see cref="Result" /> failure.
/// </summary>
/// <typeparam name="TRequest">The request type being handled.</typeparam>
/// <typeparam name="TResult">The result type returned by the pipeline (<see cref="Result" /> or <see cref="Result{T}" />).</typeparam>
internal sealed class ExceptionHandlingBehavior<TRequest, TResult> : IPipelineBehavior<TRequest, TResult>
{
    /// <summary>
    ///     The logger used to record unhandled exceptions.
    /// </summary>
    private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResult>> _logger;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ExceptionHandlingBehavior{TRequest, TResult}" /> class.
    /// </summary>
    /// <param name="logger">The logger used to record unhandled exceptions.</param>
    public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResult>> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<TResult> HandleAsync(TRequest request,
        RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception while handling {RequestName}", typeof(TRequest).Name);
            Error error = Error.Failure("Unexpected", "An unexpected error occurred.");
            return ResultFailureFactory<TResult>.Create(error);
        }
    }
}
