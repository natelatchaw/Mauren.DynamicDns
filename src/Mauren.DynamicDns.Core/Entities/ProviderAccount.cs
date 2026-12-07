namespace Mauren.DynamicDns.Core.Entities;

/// <summary>
///     Represents a saved DNS provider account holding credentials used to manage one or more <see cref="Domain" />s.
/// </summary>
public class ProviderAccount
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccount" /> class for Entity Framework Core materialization.
    /// </summary>
    private ProviderAccount()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccount" /> class with the specified name and credentials.
    /// </summary>
    /// <param name="name">The display name for the provider account.</param>
    /// <param name="credential">The provider-specific credentials; its <see cref="ProviderCredential.ProviderType" /> determines <see cref="ProviderType" />.</param>
    /// <exception cref="ArgumentException"><paramref name="name" /> is <see langword="null" />, empty, or whitespace.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="credential" /> is <see langword="null" />.</exception>
    public ProviderAccount(String name, ProviderCredential credential)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(credential);

        Name = name;
        ProviderType = credential.ProviderType;
        Credential = credential;
    }

    /// <summary>
    ///     The unique identifier of the provider account.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     The user-defined display name for this provider account.
    /// </summary>
    public String Name { get; private set; } = String.Empty;

    /// <summary>
    ///     The DNS provider service associated with this account.
    /// </summary>
    public ProviderType ProviderType { get; init; }

    /// <summary>
    ///     The provider-specific authentication credentials for this account.
    /// </summary>
    public ProviderCredential Credential { get; private set; } = null!;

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