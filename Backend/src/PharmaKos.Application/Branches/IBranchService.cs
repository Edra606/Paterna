using PharmaKos.Application.Common;

namespace PharmaKos.Application.Branches;

public interface IBranchService
{
    Task<BranchResponse> CreateAsync(SaveBranchRequest request, CurrentUser user);

    Task<IReadOnlyList<BranchResponse>> GetAllAsync(CurrentUser user);

    Task<BranchResponse> GetByIdAsync(int id, CurrentUser user);

    Task<BranchResponse> UpdateAsync(int id, SaveBranchRequest request, CurrentUser user);

    Task DeleteAsync(int id);
}
