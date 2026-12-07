using System.Text.Json;
using Mauren.DynamicDns.Core.Entities;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Mauren.DynamicDns.Infrastructure.Persistence;

/// <summary>
///     Entity Framework Core <see cref="ValueConverter{TModel,TProvider}" /> that serializes
///     <see cref="ProviderCredential" /> values to JSON and encrypts them using ASP.NET Core Data Protection.
/// </summary>
public class EncryptedProviderCredentialConverter : ValueConverter<ProviderCredential, String>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="EncryptedProviderCredentialConverter" /> class.
    /// </summary>
    /// <param name="dataProtectionProvider">The data protection provider used to create the credential protector.</param>
    /// <param name="serializerOptions">Optional JSON serializer options applied during serialization and deserialization.</param>
    public EncryptedProviderCredentialConverter(IDataProtectionProvider dataProtectionProvider,
        JsonSerializerOptions? serializerOptions = null) : base(
        (ProviderCredential providerCredential) =>
            Protect(providerCredential, dataProtectionProvider.CreateProtector(Purpose), serializerOptions),
        (String encrypted) =>
            Unprotect(encrypted, dataProtectionProvider.CreateProtector(Purpose), serializerOptions))
    {
    }

    /// <summary>
    ///     The Data Protection purpose string isolating encrypted provider credentials.
    /// </summary>
    private static String Purpose => String.Join('.', nameof(DynamicDns), nameof(ProviderCredential), "v1");

    /// <summary>
    ///     Serializes and encrypts a <see cref="ProviderCredential" /> for database storage.
    /// </summary>
    /// <param name="providerCredential">The credential to serialize and protect.</param>
    /// <param name="protector">The data protector used to encrypt the serialized JSON.</param>
    /// <param name="options">Optional JSON serializer options.</param>
    /// <returns>The protected payload string.</returns>
    private static String Protect(ProviderCredential providerCredential, IDataProtector protector,
        JsonSerializerOptions? options)
    {
        String value = JsonSerializer.Serialize(providerCredential, options);
        String encrypted = protector.Protect(value);
        return encrypted;
    }

    /// <summary>
    ///     Decrypts and deserializes a protected credential string read from the database.
    /// </summary>
    /// <param name="encrypted">The protected payload string stored in the database.</param>
    /// <param name="protector">The data protector used to decrypt the payload.</param>
    /// <param name="options">Optional JSON serializer options.</param>
    /// <returns>The deserialized <see cref="ProviderCredential" /> instance.</returns>
    /// <exception cref="InvalidOperationException">The decrypted payload deserialized to <see langword="null" />.</exception>
    private static ProviderCredential Unprotect(String encrypted, IDataProtector protector,
        JsonSerializerOptions? options)
    {
        String decrypted = protector.Unprotect(encrypted);
        ProviderCredential? value = JsonSerializer.Deserialize<ProviderCredential>(decrypted, options)
                                    ?? throw new InvalidOperationException(
                                        $"Failed to deserialize {nameof(ProviderCredential)}");
        return value;
    }
}