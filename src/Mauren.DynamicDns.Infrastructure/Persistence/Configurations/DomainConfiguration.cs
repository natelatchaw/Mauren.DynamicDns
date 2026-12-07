using Mauren.DynamicDns.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Configurations;

/// <summary>
///     Configures the Entity Framework Core schema mapping for the <see cref="Domain" /> entity.
/// </summary>
public class DomainConfiguration : IEntityTypeConfiguration<Domain>
{
    /// <inheritdoc />
    void IEntityTypeConfiguration<Domain>.Configure(EntityTypeBuilder<Domain> builder)
    {
        builder.HasKey(domain => domain.Id);
        builder.Property(domain => domain.Id)
            .ValueGeneratedOnAdd();

        builder.Property(domain => domain.Name)
            .HasMaxLength(253)
            .IsRequired();

        builder.Property(domain => domain.ZoneId)
            .HasMaxLength(128);

        builder.HasOne(domain => domain.Account)
            .WithMany()
            .HasForeignKey(domain => domain.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}