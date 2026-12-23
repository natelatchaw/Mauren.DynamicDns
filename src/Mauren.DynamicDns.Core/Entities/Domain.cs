using System.Diagnostics.CodeAnalysis;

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
    /// <param name="id">The optional unique identifier; defaults to a new version 7 GUID when <see langword="null" />.</param>
    /// <exception cref="ArgumentException">
    ///     <paramref name="name" /> is not a valid DNS domain name, <paramref name="accountId" /> is empty, or
    ///     <paramref name="id" /> is empty.
    /// </exception>
    public Domain(String name, Guid accountId, String? zoneId = null, Guid? id = null)
    {
        if (!TryNormalizeName(name, out String? normalized))
        {
            throw new ArgumentException("Invalid domain name provided.", nameof(name));
        }

        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("Account ID cannot be empty.", nameof(accountId));
        }

        if (id == Guid.Empty)
        {
            throw new ArgumentException("ID cannot be empty.", nameof(id));
        }

        Id = id ?? Guid.CreateVersion7();
        Name = normalized;
        AccountId = accountId;
        ZoneId = NormalizeZoneId(zoneId);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Domain" /> class with its associated <see cref="ProviderAccount" />.
    /// </summary>
    /// <param name="name">The fully qualified domain name to synchronize.</param>
    /// <param name="account">The <see cref="ProviderAccount" /> that manages the domain.</param>
    /// <param name="zoneId">The optional provider-specific hosted zone identifier.</param>
    /// <param name="id">The optional unique identifier; defaults to a new version 7 GUID when <see langword="null" />.</param>
    /// <exception cref="ArgumentException">
    ///     <paramref name="name" /> is not a valid DNS domain name, <paramref name="account" /> has an empty
    ///     <see cref="ProviderAccount.Id" />, or <paramref name="id" /> is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException"><paramref name="account" /> is <see langword="null" />.</exception>
    public Domain(String name, ProviderAccount account, String? zoneId = null, Guid? id = null) :
        this(
            name: name,
            accountId: (account ?? throw new ArgumentNullException(nameof(account))).Id,
            zoneId: zoneId,
            id: id)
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
    public String Name { get; private set; }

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
        if (!TryNormalizeName(name, out String? normalized))
        {
            throw new ArgumentException("Invalid domain name provided.", nameof(name));
        }

        Name = normalized;
    }

    /// <summary>
    ///     Updates the provider-specific hosted zone identifier for this domain.
    /// </summary>
    /// <param name="zoneId">The new hosted zone identifier, or <see langword="null" /> to clear it.</param>
    public void ChangeZoneId(String? zoneId)
    {
        ZoneId = NormalizeZoneId(zoneId);
    }

    /// <summary>
    ///     Reassigns this domain to a different <see cref="ProviderAccount" /> and clears any loaded <see cref="Account" /> reference.
    /// </summary>
    /// <param name="accountId">The identifier of the new <see cref="ProviderAccount" />.</param>
    public void ChangeAccountId(Guid accountId)
    {
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException("AccountId cannot be empty.", nameof(accountId));
        }

        AccountId = accountId;
        Account = null;
    }

    /// <summary>
    ///     Trims, lowercases, strips any trailing dot, and validates that <paramref name="name" /> is a valid DNS hostname.
    /// </summary>
    /// <param name="name">The raw domain name input.</param>
    /// <param name="normalized">When this method returns <see langword="true" />, the normalized domain name.</param>
    /// <returns><see langword="true" /> if <paramref name="name" /> is a valid DNS hostname; otherwise <see langword="false" />.</returns>
    private static Boolean TryNormalizeName(String? name, [NotNullWhen(true)] out String? normalized)
    {
        normalized = name?.Trim().TrimEnd('.').ToLowerInvariant();
        return Uri.CheckHostName(normalized) == UriHostNameType.Dns;
    }

    /// <summary>
    ///     Trims <paramref name="zoneId" /> and converts blank or whitespace-only values to <see langword="null" />.
    /// </summary>
    /// <param name="zoneId">The raw hosted zone identifier.</param>
    /// <returns>The trimmed zone identifier, or <see langword="null" /> if blank.</returns>
    private static String? NormalizeZoneId(String? zoneId) =>
        String.IsNullOrWhiteSpace(zoneId) ? null : zoneId.Trim();
}
