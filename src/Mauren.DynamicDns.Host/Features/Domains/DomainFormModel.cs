using System.ComponentModel.DataAnnotations;
using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Host.Features.Domains;

/// <summary>
///     Form model used when creating, editing, or displaying a <see cref="Domain" /> in Blazor forms.
/// </summary>
public class DomainFormModel
{
    /// <summary>
    ///     The fully qualified domain name to synchronize.
    /// </summary>
    [Required]
    [MaxLength(253)]
    public String Name { get; set; } = String.Empty;

    /// <summary>
    ///     The optional provider-specific hosted zone identifier containing the domain.
    /// </summary>
    [MaxLength(128)]
    public String? ZoneId { get; set; } = null;

    /// <summary>
    ///     The identifier of the <see cref="ProviderAccount" /> used to manage the domain.
    /// </summary>
    [Required(ErrorMessage = "Please select a provider account.")]
    public Guid? AccountId { get; set; }
}