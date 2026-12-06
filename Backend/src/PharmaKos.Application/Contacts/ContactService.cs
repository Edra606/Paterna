using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Contacts;

public class ContactService(IContactRepository contacts, IUnitOfWork unitOfWork) : IContactService
{
    public async Task<ContactResponse> CreateAsync(SaveContactRequest request)
    {
        var contact = new Contact(request.Name, request.Email, request.Message);

        contacts.Add(contact);
        await unitOfWork.SaveChangesAsync();

        return new ContactResponse(contact);
    }

    public async Task<IReadOnlyList<ContactResponse>> GetAllAsync()
    {
        var all = await contacts.ListAsync();

        return all.Select(contact => new ContactResponse(contact)).ToList();
    }

    public async Task<ContactResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<ContactResponse> UpdateAsync(int id, SaveContactRequest request)
    {
        var contact = await FindAsync(id);

        contact.UpdateDetails(request.Name, request.Email, request.Message);
        await unitOfWork.SaveChangesAsync();

        return new ContactResponse(contact);
    }

    public async Task DeleteAsync(int id)
    {
        contacts.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Contact> FindAsync(int id) =>
        await contacts.FindByIdAsync(id) ?? throw new NotFoundException("Contact not found");
}
