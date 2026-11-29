using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Customers;

public record CustomerResponse : UserResponse
{
    public CustomerResponse(Customer customer)
        : base(customer.User)
    {
        CustomerId = customer.CustomerId;
        Address = customer.Address;
    }

    public int CustomerId { get; }

    public string Address { get; }
}
