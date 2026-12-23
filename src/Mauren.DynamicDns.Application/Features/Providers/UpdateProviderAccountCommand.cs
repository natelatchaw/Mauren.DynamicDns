using Mauren.DynamicDns.Application.Abstractions.Messaging;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Application.Features.Providers;

/// <summary>
///     Command to update an existing <see cref="ProviderAccount" />'s display name and optionally rotate its credentials.
/// </summary>
/// <param name="Id">The unique identifier of the provider account to update.</param>
/// <param name="Name">The updated display name for the provider account.</param>
/// <param name="ProviderCredential">Optional replacement credentials; <see langword="null" /> preserves existing credentials.</param>
public sealed record UpdateProviderAccountCommand(
    Guid Id,
    String Name,
    ProviderCredential? ProviderCredential = null) : ICommand;
