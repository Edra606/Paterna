using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Branch : AuditableEntity
{
    private Branch()
    {
    }

    public Branch(
        Pharmacy pharmacy,
        int license,
        string? branchName,
        string? address,
        string? phoneNumber,
        bool isActive = true)
    {
        Pharmacy = pharmacy;
        PharmacyId = pharmacy.LicenseId;
        License = Guard.Positive(license, "Branch license");
        BranchName = Guard.Required(branchName, "Branch name", 150);
        Address = Guard.Required(address, "Address", 255);
        PhoneNumber = Guard.Required(phoneNumber, "Phone number", 30);
        IsActive = isActive;
    }

    public int BranchId { get; private set; }

    public string BranchName { get; private set; } = string.Empty;

    public int License { get; private set; }

    public bool IsActive { get; private set; }

    public string Address { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string? LicenseImage { get; private set; }

    public int PharmacyId { get; private set; }

    public Pharmacy Pharmacy { get; private set; } = null!;

    public bool BelongsTo(Pharmacy pharmacy) => PharmacyId == pharmacy.LicenseId;

    /// <summary>Changes the branch. A null value keeps the current one.</summary>
    public void UpdateDetails(
        string? branchName,
        int? license,
        string? address,
        string? phoneNumber,
        string? licenseImage,
        bool? isActive)
    {
        BranchName = Guard.Required(branchName ?? BranchName, "Branch name", 150);
        License = Guard.Positive(license ?? License, "Branch license");
        Address = Guard.Required(address ?? Address, "Address", 255);
        PhoneNumber = Guard.Required(phoneNumber ?? PhoneNumber, "Phone number", 30);
        LicenseImage = Guard.Optional(licenseImage ?? LicenseImage, "License image", 255);
        IsActive = isActive ?? IsActive;
    }

    public void MoveTo(Pharmacy pharmacy)
    {
        Pharmacy = pharmacy;
        PharmacyId = pharmacy.LicenseId;
    }
}
