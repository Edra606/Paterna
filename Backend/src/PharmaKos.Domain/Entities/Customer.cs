using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Customer : UserProfile
{
    private Customer()
    {
    }

    public Customer(User user, string? address)
        : base(user, RoleNames.Customer)
    {
        Address = Guard.Required(address, "Address", 255);
    }

    public int CustomerId { get; private set; }

    public string Address { get; private set; } = string.Empty;

    /// <summary>Changes the customer and their account. A null value keeps the current one.</summary>
    public void UpdateDetails(string? firstName, string? lastName, string? email, string? address)
    {
        User.UpdateDetails(firstName, lastName, email);
        Address = Guard.Required(address ?? Address, "Address", 255);
    }
}
