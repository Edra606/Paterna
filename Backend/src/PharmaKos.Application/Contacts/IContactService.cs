namespace PharmaKos.Application.Contacts;

public interface IContactService
{
    Task<ContactResponse> CreateAsync(SaveContactRequest request);

    Task<IReadOnlyList<ContactResponse>> GetAllAsync();

    Task<ContactResponse> GetByIdAsync(int id);

    Task<ContactResponse> UpdateAsync(int id, SaveContactRequest request);

    Task DeleteAsync(int id);
}
