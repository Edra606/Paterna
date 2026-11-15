using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

/// <summary>A message sent through the contact page.</summary>
public class Contact : AuditableEntity
{
    private const int MaxMessageLength = 10_000;

    private Contact()
    {
    }

    public Contact(string? name, string? email, string? message)
    {
        Name = Guard.Required(name, "Name", 100);
        Email = Guard.Email(email);
        Message = Guard.Required(message, "Message", MaxMessageLength);
    }

    public int ContactId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    /// <summary>Changes the message. A null value keeps the current one.</summary>
    public void UpdateDetails(string? name, string? email, string? message)
    {
        Name = Guard.Required(name ?? Name, "Name", 100);
        Email = Guard.Email(email ?? Email);
        Message = Guard.Required(message ?? Message, "Message", MaxMessageLength);
    }
}
