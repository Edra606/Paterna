using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class WorkScheduleConfiguration : IEntityTypeConfiguration<WorkSchedule>
{
    public void Configure(EntityTypeBuilder<WorkSchedule> builder)
    {
        builder.ToTable("WorkSchedules");
        builder.HasKey(schedule => schedule.ScheduleId);

        builder.Property(schedule => schedule.OpenHour).HasColumnType("time");
        builder.Property(schedule => schedule.ClosingHour).HasColumnType("time");
        builder.Property(schedule => schedule.Day).HasMaxLength(255);

        builder.HasOne(schedule => schedule.Branch)
            .WithMany()
            .HasForeignKey(schedule => schedule.BranchId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
