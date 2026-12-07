using Mauren.DynamicDns.Core.Entities;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Configurations;

/// <summary>
///     Configures the Entity Framework Core schema mapping for the <see cref="ProviderAccount" /> entity,
///     including encrypted storage for <see cref="ProviderAccount.Credential" />.
/// </summary>
internal class ProviderAccountConfiguration : IEntityTypeConfiguration<ProviderAccount>
{
    /// <summary>
    ///     The value converter that serializes and encrypts <see cref="ProviderCredential" /> instances.
    /// </summary>
    private readonly ValueConverter<ProviderCredential, String> _credentialConverter;

    /// <summary>
    ///     Initializes a new instance of the <see cref="ProviderAccountConfiguration" /> class.
    /// </summary>
    /// <param name="protectionProvider">The data protection provider used to encrypt stored credentials.</param>
    public ProviderAccountConfiguration(IDataProtectionProvider protectionProvider)
    {
        _credentialConverter = new EncryptedProviderCredentialConverter(protectionProvider);
    }

    /// <inheritdoc />
    void IEntityTypeConfiguration<ProviderAccount>.Configure(EntityTypeBuilder<ProviderAccount> builder)
    {
        builder.HasKey(providerAccount => providerAccount.Id);
        builder.Property(providerAccount => providerAccount.Id)
            .ValueGeneratedOnAdd();

        builder.Property(providerAccount => providerAccount.Name)
            .HasMaxLength(253)
            .IsRequired();

        builder.Property(providerAccount => providerAccount.ProviderType)
            .HasConversion<String>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(providerAccount => providerAccount.Credential)
            .HasConversion(_credentialConverter)
            .IsRequired();
    }
}