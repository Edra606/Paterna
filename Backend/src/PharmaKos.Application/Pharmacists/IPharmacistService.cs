using PharmaKos.Application.Common;

namespace PharmaKos.Application.Pharmacists;

public interface IPharmacistService
{
    Task<PharmacistResponse> CreateAsync(CreatePharmacistRequest request, CurrentUser user);

    Task<IReadOnlyList<PharmacistResponse>> GetAllAsync(CurrentUser user);

    Task<PharmacistResponse> GetByIdAsync(int id, CurrentUser user);

    Task<PharmacistResponse> UpdateAsync(int id, UpdatePharmacistRequest request, CurrentUser user);

    Task DeleteAsync(int id);
}
