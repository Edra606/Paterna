using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class PharmacistConfiguration : IEntityTypeConfiguration<Pharmacist>
{
    public void Configure(EntityTypeBuilder<Pharmacist> builder)
    {
        builder.ToTable("Pharmacists");
        builder.HasKey(pharmacist => pharmacist.PharmacistId);

        builder.Property(pharmacist => pharmacist.Status)
            .HasConversion(
                status => status.ToString().ToLowerInvariant(),
                value => Enum.Parse<PharmacistStatus>(value, true))
            .HasColumnType("enum('pending','approved','rejected')");

        builder.HasOne(pharmacist => pharmacist.User)
            .WithOne()
            .HasForeignKey<Pharmacist>(pharmacist => pharmacist.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pharmacist => pharmacist.Branch)
            .WithMany()
            .HasForeignKey(pharmacist => pharmacist.BranchId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
