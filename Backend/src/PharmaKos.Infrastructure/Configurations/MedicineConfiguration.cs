using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
{
    public void Configure(EntityTypeBuilder<Medicine> builder)
    {
        builder.ToTable("Medicines");
        builder.HasKey(medicine => medicine.MedicineId);

        builder.Property(medicine => medicine.Name).HasMaxLength(150);
        builder.Property(medicine => medicine.Description).HasMaxLength(255);

        builder.HasOne(medicine => medicine.Category)
            .WithMany()
            .HasForeignKey(medicine => medicine.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
