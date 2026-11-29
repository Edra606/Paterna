using PharmaKos.Application.Common;

namespace PharmaKos.Application.Customers;

public interface ICustomerService
{
    Task<CustomerResponse> RegisterAsync(RegisterCustomerRequest request);

    Task<IReadOnlyList<CustomerResponse>> GetAllAsync();

    Task<CustomerResponse> GetByIdAsync(int id);

    Task<CustomerResponse> UpdateAsync(int id, UpdateCustomerRequest request, CurrentUser user);

    Task DeleteAsync(int id);
}
