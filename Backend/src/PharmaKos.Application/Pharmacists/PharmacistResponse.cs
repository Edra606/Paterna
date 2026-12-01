using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Pharmacists;

public record PharmacistResponse : UserResponse
{
    public PharmacistResponse(Pharmacist pharmacist)
        : base(pharmacist.User)
    {
        PharmacistId = pharmacist.PharmacistId;
        BranchId = pharmacist.BranchId;
        Status = pharmacist.Status.ToString().ToLowerInvariant();
    }

    public int PharmacistId { get; }

    public int? BranchId { get; }

    public string Status { get; }
}
