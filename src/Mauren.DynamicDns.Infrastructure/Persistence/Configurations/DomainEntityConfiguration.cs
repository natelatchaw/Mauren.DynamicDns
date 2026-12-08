using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Configurations;

/// <summary>
///     Configures the Entity Framework Core schema mapping for the <see cref="DomainEntity" /> persistence entity.
/// </summary>
internal class DomainEntityConfiguration : IEntityTypeConfiguration<DomainEntity>
{
    /// <inheritdoc />
    void IEntityTypeConfiguration<DomainEntity>.Configure(EntityTypeBuilder<DomainEntity> builder)
    {
        builder.ToTable("Domains");

        builder.HasKey(domain => domain.Id);
        builder.Property(domain => domain.Id)
            .ValueGeneratedOnAdd();

        builder.Property(domain => domain.Name)
            .HasMaxLength(253)
            .IsRequired();
        builder.HasIndex(domain => domain.Name)
            .IsUnique();

        builder.Property(domain => domain.ZoneId)
            .HasMaxLength(128);

        builder.HasOne(domain => domain.Account)
            .WithMany()
            .HasForeignKey(domain => domain.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}