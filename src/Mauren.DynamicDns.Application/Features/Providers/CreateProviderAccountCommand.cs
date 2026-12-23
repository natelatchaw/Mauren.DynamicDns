using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Command to create and persist a new <see cref="ProviderAccount" />.
/// </summary>
/// <param name="Name">The display name for the new provider account.</param>
/// <param name="ProviderCredential">The authentication credentials for the provider account.</param>
public record CreateProviderAccountCommand(String Name, ProviderCredential ProviderCredential) : ICommand<Guid>;
