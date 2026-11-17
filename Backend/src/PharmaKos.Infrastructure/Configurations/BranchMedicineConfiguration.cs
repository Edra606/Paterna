using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class BranchMedicineConfiguration : IEntityTypeConfiguration<BranchMedicine>
{
    public void Configure(EntityTypeBuilder<BranchMedicine> builder)
    {
        builder.ToTable("BranchMedicines");
        builder.HasKey(branchMedicine => branchMedicine.Id);

        builder.HasOne(branchMedicine => branchMedicine.Branch)
            .WithMany()
            .HasForeignKey(branchMedicine => branchMedicine.BranchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(branchMedicine => branchMedicine.Medicine)
            .WithMany()
            .HasForeignKey(branchMedicine => branchMedicine.MedicineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(branchMedicine => new { branchMedicine.BranchId, branchMedicine.MedicineId }).IsUnique();
    }
}
