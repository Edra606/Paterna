using System.Text.Json.Serialization;
using PharmaKos.Application.Pharmacies;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Branches;

public record BranchResponse
{
    public BranchResponse(Branch branch)
    {
        BranchId = branch.BranchId;
        BranchName = branch.BranchName;
        License = branch.License;
        IsActive = branch.IsActive;
        Address = branch.Address;
        PhoneNumber = branch.PhoneNumber;
        LicenseImage = branch.LicenseImage;
        PharmacyId = branch.PharmacyId;
        CreatedAt = branch.CreatedAt;
        UpdatedAt = branch.UpdatedAt;
        Pharmacy = new PharmacyResponse(branch.Pharmacy);
    }

    public int BranchId { get; }

    public string BranchName { get; }

    public int License { get; }

    public bool IsActive { get; }

    public string Address { get; }

    public string PhoneNumber { get; }

    public string? LicenseImage { get; }

    public int PharmacyId { get; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; }

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; }

    public PharmacyResponse Pharmacy { get; }
}
