using PharmaKos.Application.Common;

namespace PharmaKos.Application.Pharmacies;

public interface IPharmacyService
{
    /// <summary>Creates the owner's account, the pharmacy and its branches together.</summary>
    Task<PharmacyRegistrationResult> RegisterAsync(RegisterPharmacyRequest request);

    Task<IReadOnlyList<PharmacyResponse>> GetAllAsync();

    Task<PharmacyResponse> GetByIdAsync(int licenseId);

    Task<PharmacyResponse> UpdateAsync(int licenseId, UpdatePharmacyRequest request, CurrentUser user);

    Task DeleteAsync(int licenseId);
}
