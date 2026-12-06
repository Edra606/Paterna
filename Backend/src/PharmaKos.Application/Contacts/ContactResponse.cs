using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Contacts;

public record ContactResponse
{
    public ContactResponse(Contact contact)
    {
        ContactId = contact.ContactId;
        Name = contact.Name;
        Email = contact.Email;
        Message = contact.Message;
    }

    public int ContactId { get; }

    public string Name { get; }

    public string Email { get; }

    public string Message { get; }
}
