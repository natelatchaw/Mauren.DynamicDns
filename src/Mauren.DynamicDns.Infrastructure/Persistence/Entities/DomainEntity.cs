using System.ComponentModel.DataAnnotations;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Entities;

/// <summary>
///     Persistence entity representing a stored domain record in the <c>Domains</c> table.
/// </summary>
internal sealed class DomainEntity
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DomainEntity" /> class for Entity Framework Core materialization.
    /// </summary>
    private DomainEntity()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="DomainEntity" /> class.
    /// </summary>
    /// <param name="id">The unique identifier of the domain record.</param>
    /// <param name="name">The fully qualified domain name to synchronize.</param>
    /// <param name="accountId">The identifier of the associated <see cref="ProviderAccountEntity" />.</param>
    /// <param name="zoneId">The optional provider-specific hosted zone identifier.</param>
    /// <exception cref="ArgumentException"><paramref name="id" /> is <see cref="Guid.Empty" />.</exception>
    public DomainEntity(Guid id, String name, Guid accountId, String? zoneId = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException($"{nameof(id)} cannot be empty", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(name);

        Id = id;
        Name = name;
        ZoneId = zoneId;
        AccountId = accountId;
    }

    /// <summary>
    ///     The unique identifier of the persisted domain record.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The fully qualified domain name to keep synchronized.
    /// </summary>
    [MaxLength(253)]
    public String Name { get; private set; } = String.Empty;

    /// <summary>
    ///     The optional provider-specific hosted zone identifier containing this domain.
    /// </summary>
    [MaxLength(128)]
    public String? ZoneId { get; private set; }

    /// <summary>
    ///     The foreign key identifier of the managing <see cref="ProviderAccountEntity" />.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    ///     The navigation reference to the managing <see cref="ProviderAccountEntity" />.
    /// </summary>
    public ProviderAccountEntity Account { get; private set; } = null!;

    /// <summary>
    ///     Updates the stored domain name.
    /// </summary>
    /// <param name="name">The new fully qualified domain name.</param>
    public void Rename(String name)
    {
        Name = name;
    }

    /// <summary>
    ///     Updates the stored hosted zone identifier.
    /// </summary>
    /// <param name="zoneId">The new hosted zone identifier, or <see langword="null" /> to clear it.</param>
    public void ChangeZoneId(String? zoneId)
    {
        ZoneId = zoneId;
    }

    /// <summary>
    ///     Updates the foreign key referencing the managing <see cref="ProviderAccountEntity" />.
    /// </summary>
    /// <param name="accountId">The identifier of the new managing provider account.</param>
    public void ChangeAccountId(Guid accountId)
    {
        AccountId = accountId;
    }
}
