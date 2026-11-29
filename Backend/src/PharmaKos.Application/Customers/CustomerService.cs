using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Common;
using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Customers;

public class CustomerService(
    ICustomerRepository customers,
    UserAccountFactory accounts,
    IUnitOfWork unitOfWork) : ICustomerService
{
    public async Task<CustomerResponse> RegisterAsync(RegisterCustomerRequest request)
    {
        var account = await accounts.CreateAsync(request, RoleNames.Customer);
        var customer = new Customer(account, request.Address);

        customers.Add(customer);
        await unitOfWork.SaveChangesAsync();

        return new CustomerResponse(customer);
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync()
    {
        var all = await customers.ListAsync();

        return all.Select(customer => new CustomerResponse(customer)).ToList();
    }

    public async Task<CustomerResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<CustomerResponse> UpdateAsync(int id, UpdateCustomerRequest request, CurrentUser user)
    {
        var customer = user.IsAdmin ? await FindAsync(id) : await FindOwnAsync(id, user);

        await accounts.EnsureEmailIsFreeAsync(request.Email, customer.UserId);

        customer.UpdateDetails(request.FirstName, request.LastName, request.Email, request.Address);
        await unitOfWork.SaveChangesAsync();

        return new CustomerResponse(customer);
    }

    public async Task DeleteAsync(int id)
    {
        customers.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Customer> FindAsync(int id) =>
        await customers.FindByIdAsync(id) ?? throw new NotFoundException("Customer not found");

    /// <summary>
    /// Customers may only change themselves. The profile page sends the user ID instead of the
    /// customer ID, so both are accepted, but only when they belong to the signed-in customer.
    /// </summary>
    private async Task<Customer> FindOwnAsync(int id, CurrentUser user)
    {
        var own = await customers.FindByUserIdAsync(user.UserId)
            ?? throw new NotFoundException("Customer not found");

        if (id != own.CustomerId && id != own.UserId)
        {
            throw new AccessDeniedException("You can only change your own profile");
        }

        return own;
    }
}
