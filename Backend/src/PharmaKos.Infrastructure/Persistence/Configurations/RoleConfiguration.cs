using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(role => role.RoleId);

        builder.Property(role => role.RoleName).HasMaxLength(50);

        builder.HasIndex(role => role.RoleName).IsUnique();
    }
}
