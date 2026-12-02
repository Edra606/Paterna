using PharmaKos.Application.Common;

namespace PharmaKos.Application.BranchMedicines;

public interface IBranchMedicineService
{
    Task<BranchMedicineResponse> CreateAsync(SaveBranchMedicineRequest request, CurrentUser user);

    Task<IReadOnlyList<BranchMedicineResponse>> GetAllAsync(CurrentUser user);

    Task<IReadOnlyList<BranchMedicineResponse>> GetByBranchAsync(int branchId, CurrentUser user);

    Task<BranchMedicineResponse> GetByIdAsync(int id, CurrentUser user);

    Task<BranchMedicineResponse> UpdateAsync(int id, SaveBranchMedicineRequest request, CurrentUser user);

    Task DeleteAsync(int id, CurrentUser user);
}
