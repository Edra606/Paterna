using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

/// <summary>The mapping that the Reminders and Reports tables have in common.</summary>
public abstract class CustomerEntryConfiguration<TEntry>(string tableName) : IEntityTypeConfiguration<TEntry>
    where TEntry : CustomerEntry
{
    public virtual void Configure(EntityTypeBuilder<TEntry> builder)
    {
        builder.ToTable(tableName);
        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.Description).HasMaxLength(255);

        builder.HasOne(entry => entry.Customer)
            .WithMany()
            .HasForeignKey(entry => entry.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entry => entry.Medicine)
            .WithMany()
            .HasForeignKey(entry => entry.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
