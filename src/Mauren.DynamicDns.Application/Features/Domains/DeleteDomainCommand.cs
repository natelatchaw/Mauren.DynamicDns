using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Command to delete an existing synchronized domain entry.
/// </summary>
/// <param name="Id">The unique identifier of the domain to delete.</param>
public record DeleteDomainCommand(Guid Id) : ICommand;
