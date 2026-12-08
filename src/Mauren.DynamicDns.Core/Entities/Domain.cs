namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Represents a domain name whose DNS record is synchronized by the application
///     using a configured <see cref="ProviderAccount" />.
/// </summary>
public class Domain
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Domain" /> class.
    /// </summary>
    /// <param name="name">The fully qualified domain name to synchronize.</param>
    /// <param name="accountId">The identifier of the <see cref="ProviderAccount" /> that manages the domain.</param>
    /// <param name="zoneId">The optional provider-specific hosted zone identifier.</param>
    /// <exception cref="ArgumentException"><paramref name="name" /> is <see langword="null" />, empty, or whitespace.</exception>
    public Domain(String name, Guid accountId, String? zoneId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name;
        AccountId = accountId;
        ZoneId = zoneId;
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Domain" /> class with its associated <see cref="ProviderAccount" />.
    /// </summary>
    /// <param name="name">The fully qualified domain name to synchronize.</param>
    /// <param name="account">The <see cref="ProviderAccount" /> that manages the domain.</param>
    /// <param name="zoneId">The optional provider-specific hosted zone identifier.</param>
    /// <exception cref="ArgumentException"><paramref name="name" /> is <see langword="null" />, empty, or whitespace.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="account" /> is <see langword="null" />.</exception>
    public Domain(String name, ProviderAccount account, String? zoneId = null) : this(name,
        (account ?? throw new ArgumentNullException(nameof(account))).Id, zoneId)
    {
        Account = account;
    }

    /// <summary>
    ///     The unique identifier of the domain entry.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The fully qualified domain name to keep synchronized (for example <c>home.example.com</c>).
    /// </summary>
    public String Name { get; private set; } = String.Empty;

    /// <summary>
    ///     The provider-specific hosted zone identifier containing this domain, if required by the provider.
    /// </summary>
    public String? ZoneId { get; private set; }

    /// <summary>
    ///     The identifier of the <see cref="ProviderAccount" /> used to manage this domain.
    /// </summary>
    public Guid AccountId { get; private set; }

    /// <summary>
    ///     The optional navigation reference to the <see cref="ProviderAccount" /> used to manage this domain,
    ///     or <see langword="null" /> when not loaded.
    /// </summary>
    public ProviderAccount? Account { get; private set; }

    /// <summary>
    ///     Updates the domain name for this entry.
    /// </summary>
    /// <param name="name">The new fully qualified domain name.</param>
    /// <exception cref="ArgumentException"><paramref name="name" /> is <see langword="null" />, empty, or whitespace.</exception>
    public void Rename(String name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>
    ///     Updates the provider-specific hosted zone identifier for this domain.
    /// </summary>
    /// <param name="zoneId">The new hosted zone identifier, or <see langword="null" /> to clear it.</param>
    public void ChangeZoneId(String? zoneId)
    {
        ZoneId = zoneId;
    }

    /// <summary>
    ///     Reassigns this domain to a different <see cref="ProviderAccount" /> and clears any loaded <see cref="Account" /> reference.
    /// </summary>
    /// <param name="accountId">The identifier of the new <see cref="ProviderAccount" />.</param>
    public void ChangeAccountId(Guid accountId)
    {
        AccountId = accountId;
        Account = null;
    }
}