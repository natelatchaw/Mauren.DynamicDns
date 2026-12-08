using Mauren.DynamicDns.Core.Entities;
using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Configurations;

/// <summary>
///     Configures the Entity Framework Core schema mapping for the <see cref="ProviderAccount" /> entity,
///     including encrypted storage for <see cref="ProviderAccount.Credential" />.
/// </summary>
internal class ProviderAccountEntityConfiguration : IEntityTypeConfiguration<ProviderAccountEntity>
{
    /// <inheritdoc />
    void IEntityTypeConfiguration<ProviderAccountEntity>.Configure(EntityTypeBuilder<ProviderAccountEntity> builder)
    {
        builder.ToTable("ProviderAccounts");

        builder.HasKey(account => account.Id);
        builder.Property(account => account.Id)
            .ValueGeneratedOnAdd();

        builder.Property(account => account.Name)
            .HasMaxLength(253)
            .IsRequired();
        builder.HasIndex(account => account.Name)
            .IsUnique();

        builder.Property(account => account.ProviderType)
            .HasConversion<String>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(account => account.EncryptedCredential)
            .IsRequired();
    }
}