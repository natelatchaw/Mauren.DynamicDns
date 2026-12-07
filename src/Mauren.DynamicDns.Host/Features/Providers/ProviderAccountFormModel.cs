using System.ComponentModel.DataAnnotations;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Host.Features.Providers;

/// <summary>
///     Base form model for creating or editing a <see cref="ProviderAccount" /> in Blazor forms.
/// </summary>
public abstract class ProviderAccountFormModel
{
    /// <summary>
    ///     The user-defined display name for the provider account.
    /// </summary>
    [Required]
    [MaxLength(253)]
    public String Name { get; set; } = String.Empty;

    /// <summary>
    ///     Converts the provider-specific form inputs into a domain <see cref="ProviderCredential" /> instance.
    /// </summary>
    /// <returns>The constructed <see cref="ProviderCredential" />.</returns>
    public abstract ProviderCredential ToCredential();
}