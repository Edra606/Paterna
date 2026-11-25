using PharmaKos.Application.Users;

namespace PharmaKos.Application.Pharmacies;

public record RegisterPharmacyRequest : RegisterUserRequest
{
    public string? PharmacyName { get; init; }

    public int? LicenseId { get; init; }

    public string? BusinessNumber { get; init; }

    public string? Location { get; init; }

    public IReadOnlyList<RegisterBranchRequest>? Branches { get; init; }
}

public record RegisterBranchRequest
{
    public string? BranchName { get; init; }

    public string? Address { get; init; }

    public string? PhoneNumber { get; init; }

    /// <summary>The sign-up page sends the phone number under this name.</summary>
    public string? Phone { get; init; }
}

public record UpdatePharmacyRequest
{
    public string? Name { get; init; }

    public string? BusinessNumber { get; init; }

    public string? Logo { get; init; }

    public string? Location { get; init; }
}
