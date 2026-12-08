using Mauren.DynamicDns.Core.Entities;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Entities;

/// <summary>
///     Persistence entity representing a stored provider account record in the <c>ProviderAccounts</c> table.
/// </summary>
internal sealed class ProviderAccountEntity
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccountEntity" /> class for Entity Framework Core
    ///     materialization.
    /// </summary>
    private ProviderAccountEntity()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccountEntity" /> class.
    /// </summary>
    /// <param name="name">The display name for the provider account.</param>
    /// <param name="providerType">The DNS provider service type associated with the account.</param>
    /// <param name="encryptedCredential">The protected credential payload produced by <see cref="ICredentialProtector" />.</param>
    /// <exception cref="ArgumentException">
    ///     <paramref name="name" /> or <paramref name="encryptedCredential" /> is <see langword="null" />, empty, or
    ///     whitespace.
    /// </exception>
    public ProviderAccountEntity(String name, ProviderType providerType, String encryptedCredential)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(encryptedCredential);

        Name = name;
        ProviderType = providerType;
        EncryptedCredential = encryptedCredential;
    }

    /// <summary>
    ///     The unique identifier of the persisted provider account record.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The user-defined display name for the provider account.
    /// </summary>
    public String Name { get; private set; } = String.Empty;

    /// <summary>
    ///     The DNS provider service associated with this account.
    /// </summary>
    public ProviderType ProviderType { get; private set; }

    /// <summary>
    ///     The encrypted credential payload stored at rest.
    /// </summary>
    public String EncryptedCredential { get; private set; } = String.Empty;

    /// <summary>
    ///     Updates the stored display name of the provider account.
    /// </summary>
    /// <param name="name">The new display name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="name" /> is <see langword="null" />.</exception>
    public void Rename(String name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    /// <summary>
    ///     Updates the stored DNS provider service type.
    /// </summary>
    /// <param name="providerType">The new DNS provider service type.</param>
    public void SetProviderType(ProviderType providerType)
    {
        ProviderType = providerType;
    }

    /// <summary>
    ///     Replaces the stored encrypted credential payload.
    /// </summary>
    /// <param name="encryptedCredential">The new protected credential payload.</param>
    /// <exception cref="ArgumentNullException"><paramref name="encryptedCredential" /> is <see langword="null" />.</exception>
    public void SetEncryptedCredential(String encryptedCredential)
    {
        ArgumentNullException.ThrowIfNull(encryptedCredential);
        EncryptedCredential = encryptedCredential;
    }
}