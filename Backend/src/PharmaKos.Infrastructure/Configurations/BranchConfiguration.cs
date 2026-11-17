using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");
        builder.HasKey(branch => branch.BranchId);

        builder.Property(branch => branch.BranchName).HasMaxLength(150);
        builder.Property(branch => branch.Address).HasMaxLength(255);
        builder.Property(branch => branch.PhoneNumber).HasMaxLength(30);
        builder.Property(branch => branch.LicenseImage).HasMaxLength(255);

        builder.HasOne(branch => branch.Pharmacy)
            .WithMany(pharmacy => pharmacy.Branches)
            .HasForeignKey(branch => branch.PharmacyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
