using PharmaKos.Application.Branches;
using PharmaKos.Application.Users;

namespace PharmaKos.Application.Pharmacies;

public record PharmacyRegistrationResult(
    UserResponse Owner,
    PharmacyResponse Pharmacy,
    IReadOnlyList<BranchResponse> Branches);
