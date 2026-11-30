namespace PharmaKos.Application.Branches;

/// <summary>Used to create and to update a branch. On update, missing fields keep their current value.</summary>
public record SaveBranchRequest
{
    public string? BranchName { get; init; }

    public int? License { get; init; }

    public bool? IsActive { get; init; }

    public string? Address { get; init; }

    public string? PhoneNumber { get; init; }

    public string? LicenseImage { get; init; }

    public int? PharmacyId { get; init; }
}
