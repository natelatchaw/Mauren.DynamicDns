using Mauren.DynamicDns.Application.Abstractions.Messaging;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Command to update an existing synchronized domain entry.
/// </summary>
/// <param name="Id">The unique identifier of the domain to update.</param>
/// <param name="Name">The updated fully qualified domain name.</param>
/// <param name="AccountId">The identifier of the provider account that manages the domain.</param>
/// <param name="ZoneId">The optional updated provider-specific hosted zone identifier.</param>
public record UpdateDomainCommand(Guid Id, String Name, Guid AccountId, String? ZoneId = null) : ICommand;
