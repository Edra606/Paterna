using PharmaKos.Application.Customers;
using PharmaKos.Application.Pharmacies;
using PharmaKos.Application.Pharmacists;
using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Profiles;

/// <summary>An account together with the details that belong to its role. The other details are null.</summary>
public record ProfileResponse : UserResponse
{
    public ProfileResponse(User user)
        : base(user)
    {
    }

    public CustomerResponse? Customer { get; init; }

    public PharmacistResponse? Pharmacist { get; init; }

    public PharmacyResponse? Pharmacy { get; init; }

    public AdministratorDetails? Administrator { get; init; }
}

public record AdministratorDetails(int AdministratorId, string Department);
