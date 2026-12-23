namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Represents a saved DNS provider account holding credentials used to manage one or more <see cref="Domain" />s.
/// </summary>
public class ProviderAccount
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccount" /> class with the specified name and credentials.
    /// </summary>
    /// <param name="name">The display name for the provider account.</param>
    /// <param name="credential">The provider-specific credentials; its <see cref="ProviderCredential.ProviderType" /> determines <see cref="ProviderType" />.</param>
    /// <param name="id">An optional pre-assigned identifier, or <see langword="null" /> to generate a new version 7 <see cref="Guid" />.</param>
    /// <exception cref="ArgumentException"><paramref name="name" /> is <see langword="null" />, empty, or whitespace, or <paramref name="id" /> is <see cref="Guid.Empty" />.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="credential" /> is <see langword="null" />.</exception>
    public ProviderAccount(String name, ProviderCredential credential, Guid? id = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(credential);

        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id cannot be empty.", nameof(id));
        }

        Id = id ?? Guid.CreateVersion7();
        Name = name;
        Credential = credential;
    }

    /// <summary>
    ///     The unique identifier of the provider account.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The user-defined display name for this provider account.
    /// </summary>
    public String Name { get; private set; }

    /// <summary>
    ///     The DNS provider service associated with this account.
    /// </summary>
    public ProviderType ProviderType => Credential.ProviderType;

    /// <summary>
    ///     The provider-specific authentication credentials for this account.
    /// </summary>
    public ProviderCredential Credential { get; private set; }

    /// <summary>
    ///     Updates the display name of this provider account.
    /// </summary>
    /// <param name="name">The new display name.</param>
    /// <exception cref="ArgumentException"><paramref name="name" /> is <see langword="null" />, empty, or whitespace.</exception>
    public void Rename(String name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>
    ///     Replaces the stored credentials for this provider account.
    /// </summary>
    /// <param name="credential">The new credentials matching this account's <see cref="ProviderType" />.</param>
    /// <exception cref="ArgumentNullException"><paramref name="credential" /> is <see langword="null" />.</exception>
    /// <exception cref="InvalidOperationException">
    ///     <paramref name="credential" /> is for a different <see cref="Entities.ProviderType" /> than this account.
    /// </exception>
    public void RotateCredential(ProviderCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        if (credential.ProviderType != ProviderType)
            throw new InvalidOperationException(
                $"Cannot assign {credential.ProviderType} to a {ProviderType} account.");
        Credential = credential;
    }
}
