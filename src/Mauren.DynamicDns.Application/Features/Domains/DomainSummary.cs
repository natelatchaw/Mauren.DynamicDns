using Mauren.DynamicDns.Application.Features.Providers;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Domains;

/// <summary>
///     Lightweight read projection of a configured <see cref="Domain" /> and its associated provider account.
/// </summary>
/// <param name="Id">The unique identifier of the domain.</param>
/// <param name="Name">The fully qualified domain name.</param>
/// <param name="Account">The summary projection of the provider account that manages the domain.</param>
/// <param name="ZoneId">The optional provider-specific hosted zone identifier.</param>
public record DomainSummary(Guid Id, String Name, ProviderAccountSummary Account, String? ZoneId = null);