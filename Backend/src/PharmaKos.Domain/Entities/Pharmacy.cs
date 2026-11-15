using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Pharmacy : AuditableEntity
{
    private readonly List<Branch> _branches = [];

    private Pharmacy()
    {
    }

    public Pharmacy(int licenseId, User owner, string? name, string? businessNumber, string? location)
    {
        LicenseId = Guard.Positive(licenseId, "License ID");
        Owner = owner;
        UserId = owner.UserId;
        Name = Guard.Required(name, "Pharmacy name", 150);
        BusinessNumber = Guard.Required(businessNumber, "Business number", 50);
        Location = Guard.Required(location, "Location", 255);
    }

    /// <summary>The official license number. It is typed in, not generated.</summary>
    public int LicenseId { get; private set; }

    public int? UserId { get; private set; }

    public User? Owner { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string BusinessNumber { get; private set; } = string.Empty;

    public string? Logo { get; private set; }

    public string Location { get; private set; } = string.Empty;

    public IReadOnlyCollection<Branch> Branches => _branches;

    public bool IsOwnedBy(int userId) => UserId == userId;

    public Branch OpenBranch(string? branchName, string? address, string? phoneNumber)
    {
        var branch = new Branch(this, LicenseId, branchName, address, phoneNumber);
        _branches.Add(branch);

        return branch;
    }

    /// <summary>Changes the pharmacy. A null value keeps the current one.</summary>
    public void UpdateDetails(string? name, string? businessNumber, string? logo, string? location)
    {
        Name = Guard.Required(name ?? Name, "Pharmacy name", 150);
        BusinessNumber = Guard.Required(businessNumber ?? BusinessNumber, "Business number", 50);
        Logo = Guard.Optional(logo ?? Logo, "Logo", 255);
        Location = Guard.Required(location ?? Location, "Location", 255);
    }
}
