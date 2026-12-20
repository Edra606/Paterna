using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Configurations;

public class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("Contacts");
        builder.HasKey(contact => contact.ContactId);

        builder.Property(contact => contact.Name).HasMaxLength(100);
        builder.Property(contact => contact.Email).HasMaxLength(150);
        builder.Property(contact => contact.Message).HasColumnType("text");
    }
}
