using System.Reflection;
using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Application.Abstractions.Validation;
using Mauren.DynamicDns.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Mauren.DynamicDns.Application.Extensions;

/// <summary>
///     Extension methods for setting up the CQRS pipeline in an <see cref="IServiceCollection" />.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registers <see cref="IDispatcher" />, the exception-handling and validation
    ///     <see cref="IPipelineBehavior{TRequest, TResult}" /> middleware, and automatically discovers and registers
    ///     implementations of the following interfaces in the Application assembly:
    ///     <list type="bullet">
    ///         <item><see cref="ICommandHandler{TCommand}" /></item>
    ///         <item><see cref="ICommandHandler{TCommand, TResult}" /></item>
    ///         <item><see cref="IQueryHandler{TQuery, TResult}" /></item>
    ///         <item><see cref="IValidator{TRequest}" /></item>
    ///     </list>
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> to add CQRS services to.</param>
    /// <returns>The same <see cref="IServiceCollection" /> instance so that additional calls can be chained.</returns>
    public static IServiceCollection AddCqrsPipeline(this IServiceCollection services)
    {
        // Get the current assembly
        Assembly assembly = Assembly.GetExecutingAssembly();

        // Add the command and query dispatcher as a scoped service
        services.AddScoped<IDispatcher, Dispatcher>();

        // Register pipeline behavior for exception handling
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));
        // Register pipeline behavior for validation
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Get all types in the assembly
        IEnumerable<Type> types = assembly.GetTypes()
            // Filter to concrete non-generic-definition class types
            .Where((Type type) => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        // Define the open generic types to scan and register
        List<Type> targetGenericTypeDefinitions = new List<Type>
        {
            typeof(ICommandHandler<>),
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>),
            typeof(IValidator<>),
        };

        // Iterate over the discovered types
        foreach (Type type in types)
        {
            // Iterate over interfaces implemented by the type
            foreach (Type @interface in type.GetInterfaces())
            {
                // If the interface is not generic, skip it
                if (@interface.IsGenericType is false) continue;

                // Get the interface's generic type definition
                Type genericTypeDefinition = @interface.GetGenericTypeDefinition();

                // If the type definition matches a target open generic type
                if (targetGenericTypeDefinitions.Contains(genericTypeDefinition))
                {
                    // Add the type as a transient service
                    services.AddTransient(@interface, type);
                }
            }
        }

        // Return the service collection for chaining
        return services;
    }
}
