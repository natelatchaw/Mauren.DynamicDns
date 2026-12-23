using System.Collections.Concurrent;
using System.Reflection;
using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Mauren.DynamicDns.Application;

/// <summary>
///     Default <see cref="IDispatcher" /> implementation that resolves request handlers and
///     <see cref="IPipelineBehavior{TRequest, TResult}" /> instances from dependency injection.
/// </summary>
internal sealed class Dispatcher : IDispatcher
{
    /// <summary>
    ///     Caches compiled pipeline-dispatch delegates keyed by <c>(RequestType, ResultType)</c>
    ///     for <see cref="ICommand{TResult}" /> and <see cref="IQuery{TResult}" /> requests.
    /// </summary>
    private static readonly ConcurrentDictionary<(Type RequestType, Type ResultType), Object> TypedDispatchers = new();

    /// <summary>
    ///     An <see cref="IServiceProvider" /> for resolving handler and pipeline behavior instances.
    /// </summary>
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    ///     Initializes a new instance of the <see cref="Dispatcher" /> class.
    /// </summary>
    /// <param name="serviceProvider">The scoped service provider used to resolve handlers and behaviors.</param>
    public Dispatcher(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        _serviceProvider = serviceProvider;
    }

    /// <inheritdoc />
    public Task<Result> DispatchAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        ArgumentNullException.ThrowIfNull(command);

        ICommandHandler<TCommand> handler = _serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();
        return ExecutePipelineAsync(
            command,
            (CancellationToken pipelineCancellationToken) => handler.HandleAsync(command, pipelineCancellationToken),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<Result<TResult>> DispatchAsync<TResult>(ICommand<TResult> command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Func<Dispatcher, ICommand<TResult>, CancellationToken, Task<Result<TResult>>> invoker =
            (Func<Dispatcher, ICommand<TResult>, CancellationToken, Task<Result<TResult>>>)TypedDispatchers.GetOrAdd(
                (command.GetType(), typeof(Result<TResult>)),
                static ((Type RequestType, Type ResultType) key) =>
                {
                    MethodInfo method = typeof(Dispatcher)
                        .GetMethod(nameof(DispatchTypedCommandAsync), BindingFlags.Instance | BindingFlags.NonPublic)!
                        .MakeGenericMethod(key.RequestType, key.ResultType.GetGenericArguments()[0]);

                    return method
                        .CreateDelegate<
                            Func<Dispatcher, ICommand<TResult>, CancellationToken, Task<Result<TResult>>>>();
                });

        return invoker.Invoke(this, command, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Result<TResult>> DispatchAsync<TResult>(IQuery<TResult> query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        Func<Dispatcher, IQuery<TResult>, CancellationToken, Task<Result<TResult>>> invoker =
            (Func<Dispatcher, IQuery<TResult>, CancellationToken, Task<Result<TResult>>>)TypedDispatchers.GetOrAdd(
                (query.GetType(), typeof(Result<TResult>)),
                static ((Type RequestType, Type ResultType) key) =>
                {
                    MethodInfo method = typeof(Dispatcher)
                        .GetMethod(nameof(DispatchTypedQueryAsync), BindingFlags.Instance | BindingFlags.NonPublic)!
                        .MakeGenericMethod(key.RequestType, key.ResultType.GetGenericArguments()[0]);

                    return method
                        .CreateDelegate<Func<Dispatcher, IQuery<TResult>, CancellationToken, Task<Result<TResult>>>>();
                });

        return invoker.Invoke(this, query, cancellationToken);
    }

    /// <summary>
    ///     Resolves the command handler and executes the pipeline for a strongly typed command.
    /// </summary>
    /// <typeparam name="TCommand">The concrete command type.</typeparam>
    /// <typeparam name="TResult">The result value type.</typeparam>
    /// <param name="command">The command instance to dispatch.</param>
    /// <param name="cancellationToken">A token used to cancel command execution.</param>
    /// <returns>The <see cref="Result{TResult}" /> returned by the handler.</returns>
    private Task<Result<TResult>> DispatchTypedCommandAsync<TCommand, TResult>(
        ICommand<TResult> command,
        CancellationToken cancellationToken)
        where TCommand : ICommand<TResult>
    {
        TCommand typedCommand = (TCommand)command;
        ICommandHandler<TCommand, TResult> handler =
            _serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();

        return ExecutePipelineAsync(
            typedCommand,
            (CancellationToken pipelineCancellationToken) =>
                handler.HandleAsync(typedCommand, pipelineCancellationToken),
            cancellationToken);
    }

    /// <summary>
    ///     Resolves the query handler and executes the pipeline for a strongly typed query.
    /// </summary>
    /// <typeparam name="TQuery">The concrete query type.</typeparam>
    /// <typeparam name="TResult">The result value type.</typeparam>
    /// <param name="query">The query instance to dispatch.</param>
    /// <param name="cancellationToken">A token used to cancel query execution.</param>
    /// <returns>The <see cref="Result{TResult}" /> returned by the handler.</returns>
    private Task<Result<TResult>> DispatchTypedQueryAsync<TQuery, TResult>(
        IQuery<TResult> query,
        CancellationToken cancellationToken)
        where TQuery : IQuery<TResult>
    {
        TQuery typedQuery = (TQuery)query;
        IQueryHandler<TQuery, TResult> handler =
            _serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResult>>();

        return ExecutePipelineAsync(
            typedQuery,
            (CancellationToken pipelineCancellationToken) =>
                handler.HandleAsync(typedQuery, pipelineCancellationToken),
            cancellationToken);
    }

    /// <summary>
    ///     Composes all registered <see cref="IPipelineBehavior{TRequest, TResult}" /> instances around
    ///     <paramref name="handlerDelegate" /> and invokes the resulting pipeline.
    /// </summary>
    /// <typeparam name="TRequest">The request type.</typeparam>
    /// <typeparam name="TResult">The response type.</typeparam>
    /// <param name="request">The request instance being processed.</param>
    /// <param name="handlerDelegate">The terminal handler delegate.</param>
    /// <param name="cancellationToken">A token used to cancel pipeline execution.</param>
    /// <returns>The response returned by the pipeline.</returns>
    private Task<TResult> ExecutePipelineAsync<TRequest, TResult>(
        TRequest request,
        RequestHandlerDelegate<TResult> handlerDelegate,
        CancellationToken cancellationToken)
    {
        IEnumerable<IPipelineBehavior<TRequest, TResult>> behaviors =
            _serviceProvider.GetServices<IPipelineBehavior<TRequest, TResult>>();

        RequestHandlerDelegate<TResult> pipeline = behaviors
            .Reverse()
            .Aggregate(
                handlerDelegate,
                (RequestHandlerDelegate<TResult> next, IPipelineBehavior<TRequest, TResult> behavior) =>
                    (CancellationToken pipelineCancellationToken) =>
                        behavior.HandleAsync(request, next, pipelineCancellationToken));

        return pipeline.Invoke(cancellationToken);
    }
}
