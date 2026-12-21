using System.Text.Json;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.AspNetCore.DataProtection;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Defines serialization and encryption operations for protecting <see cref="ProviderCredential" /> values at rest.
/// </summary>
public interface ICredentialProtector
{
    /// <summary>
    ///     Serializes and encrypts a <see cref="ProviderCredential" /> for persistent storage.
    /// </summary>
    /// <param name="decryptedCredential">The plaintext credential to serialize and protect.</param>
    /// <returns>The protected payload string.</returns>
    String Protect(ProviderCredential decryptedCredential);

    /// <summary>
    ///     Decrypts and deserializes a protected credential payload read from persistent storage.
    /// </summary>
    /// <param name="encryptedValue">The protected payload string.</param>
    /// <returns>The deserialized <see cref="ProviderCredential" /> instance.</returns>
    /// <exception cref="InvalidOperationException">The decrypted payload deserialized to <see langword="null" />.</exception>
    ProviderCredential Unprotect(String encryptedValue);
}

/// <summary>
///     ASP.NET Core Data Protection implementation of <see cref="ICredentialProtector" />.
/// </summary>
public class CredentialProtector : ICredentialProtector
{
    /// <summary>
    ///     The Data Protection purpose string isolating encrypted provider credentials.
    /// </summary>
    private const String Purpose = "Mauren.DynamicDns.CredentialProtector.v1";

    /// <summary>
    ///     The data protector used to encrypt and decrypt serialized credential payloads.
    /// </summary>
    private readonly IDataProtector _dataProtector;

    /// <summary>
    ///     JSON serializer options configured with <see cref="ProviderCredentialJsonConverter" />.
    /// </summary>
    private readonly JsonSerializerOptions _serializerOptions;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CredentialProtector" /> class.
    /// </summary>
    /// <param name="dataProtectionProvider">The data protection provider used to create the credential protector.</param>
    /// <param name="serializerOptions">Optional JSON serializer options applied during serialization and deserialization.</param>
    public CredentialProtector(IDataProtectionProvider dataProtectionProvider,
        JsonSerializerOptions? serializerOptions = null)
    {
        _dataProtector = dataProtectionProvider.CreateProtector(Purpose);
        _serializerOptions = serializerOptions is null
            ? new JsonSerializerOptions()
            : new JsonSerializerOptions(serializerOptions);
        _serializerOptions.Converters.Add(new ProviderCredentialJsonConverter());
    }

    /// <inheritdoc />
    String ICredentialProtector.Protect(ProviderCredential decryptedCredential)
    {
        String decryptedValue = JsonSerializer.Serialize(decryptedCredential, _serializerOptions);
        String encryptedValue = _dataProtector.Protect(decryptedValue);
        return encryptedValue;
    }

    /// <inheritdoc />
    ProviderCredential ICredentialProtector.Unprotect(String encryptedValue)
    {
        String decryptedValue = _dataProtector.Unprotect(encryptedValue);
        ProviderCredential? decryptedCredential =
            JsonSerializer.Deserialize<ProviderCredential>(decryptedValue, _serializerOptions) switch
            {
                { } credential => credential,
                null => throw new InvalidOperationException($"Failed to deserialize {nameof(ProviderCredential)}")
            };
        return decryptedCredential;
    }
}
