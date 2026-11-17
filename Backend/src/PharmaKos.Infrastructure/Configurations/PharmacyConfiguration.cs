using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class PharmacyConfiguration : IEntityTypeConfiguration<Pharmacy>
{
    public void Configure(EntityTypeBuilder<Pharmacy> builder)
    {
        builder.ToTable("Pharmacies");
        builder.HasKey(pharmacy => pharmacy.LicenseId);

        builder.Property(pharmacy => pharmacy.LicenseId).ValueGeneratedNever();
        builder.Property(pharmacy => pharmacy.Name).HasMaxLength(150);
        builder.Property(pharmacy => pharmacy.BusinessNumber).HasMaxLength(50);
        builder.Property(pharmacy => pharmacy.Logo).HasMaxLength(255);
        builder.Property(pharmacy => pharmacy.Location).HasMaxLength(255);

        builder.HasOne(pharmacy => pharmacy.Owner)
            .WithOne()
            .HasForeignKey<Pharmacy>(pharmacy => pharmacy.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(pharmacy => pharmacy.BusinessNumber).IsUnique();
    }
}
