using Mauren.DynamicDns.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mauren.DynamicDns.Infrastructure.Persistence.Configurations;

/// <summary>
///     Configures the Entity Framework Core schema mapping for the <see cref="ScheduleEntity" /> persistence entity.
/// </summary>
internal class ScheduleEntityConfiguration : IEntityTypeConfiguration<ScheduleEntity>
{
    /// <inheritdoc />
    void IEntityTypeConfiguration<ScheduleEntity>.Configure(EntityTypeBuilder<ScheduleEntity> builder)
    {
        builder.ToTable("Schedules");

        builder.HasKey(schedule => schedule.Id);
        builder.Property(schedule => schedule.Id)
            .ValueGeneratedOnAdd();

        builder.Property(schedule => schedule.CronExpression)
            .HasMaxLength(128)
            .IsRequired();

        builder.HasIndex(schedule => new { schedule.DomainId, schedule.CronExpression })
            .IsUnique();

        builder.HasOne(schedule => schedule.Domain)
            .WithMany()
            .HasForeignKey(schedule => schedule.DomainId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
