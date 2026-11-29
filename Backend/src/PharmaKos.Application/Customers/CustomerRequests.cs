using PharmaKos.Application.Users;

namespace PharmaKos.Application.Customers;

public record RegisterCustomerRequest : RegisterUserRequest
{
    public string? Address { get; init; }
}

public record UpdateCustomerRequest : UpdateUserRequest
{
    public string? Address { get; init; }
}
