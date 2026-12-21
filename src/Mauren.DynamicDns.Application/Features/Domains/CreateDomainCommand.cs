using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Command to create and persist a new synchronized domain entry.
/// </summary>
/// <param name="Name">The fully qualified domain name to synchronize.</param>
/// <param name="AccountId">The identifier of the provider account that manages the domain.</param>
/// <param name="ZoneId">The optional provider-specific hosted zone identifier.</param>
public record CreateDomainCommand(String Name, Guid AccountId, String? ZoneId = null) : ICommand<Guid>;
