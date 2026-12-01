using PharmaKos.Application.Users;

namespace PharmaKos.Application.Pharmacists;

public record CreatePharmacistRequest : RegisterUserRequest
{
    public bool? IsActive { get; init; }

    public string? Status { get; init; }

    public int? BranchId { get; init; }
}

public record UpdatePharmacistRequest : UpdateUserRequest
{
    public string? Password { get; init; }

    public bool? IsActive { get; init; }

    public string? Status { get; init; }

    public int? BranchId { get; init; }
}
