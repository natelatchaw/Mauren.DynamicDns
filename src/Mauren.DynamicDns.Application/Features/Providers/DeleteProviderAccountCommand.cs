using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Command to delete an existing provider account by its identifier.
/// </summary>
/// <param name="Id">The unique identifier of the provider account to delete.</param>
public sealed record DeleteProviderAccountCommand(Guid Id) : ICommand;
