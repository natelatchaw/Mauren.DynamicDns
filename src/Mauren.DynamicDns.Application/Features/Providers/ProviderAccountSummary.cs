using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Lightweight read projection of a configured <see cref="ProviderAccount" /> without exposing credentials.
/// </summary>
/// <param name="Id">The unique identifier of the provider account.</param>
/// <param name="Name">The display name of the provider account.</param>
/// <param name="ProviderType">The DNS provider service associated with the account.</param>
public record ProviderAccountSummary(Guid Id, String Name, ProviderType ProviderType);