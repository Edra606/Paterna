using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class AdministratorConfiguration : IEntityTypeConfiguration<Administrator>
{
    public void Configure(EntityTypeBuilder<Administrator> builder)
    {
        builder.ToTable("Administrators");
        builder.HasKey(administrator => administrator.AdministratorId);

        builder.Property(administrator => administrator.Department).HasMaxLength(100);

        builder.HasOne(administrator => administrator.User)
            .WithOne()
            .HasForeignKey<Administrator>(administrator => administrator.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
