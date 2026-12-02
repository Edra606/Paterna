using PharmaKos.Application.Common;

namespace PharmaKos.Application.WorkSchedules;

public interface IWorkScheduleService
{
    Task<WorkScheduleResponse> CreateAsync(SaveWorkScheduleRequest request, CurrentUser user);

    Task<IReadOnlyList<WorkScheduleResponse>> GetAllAsync(CurrentUser user);

    Task<IReadOnlyList<WorkScheduleResponse>> GetByBranchAsync(int branchId, CurrentUser user);

    Task<WorkScheduleResponse> GetByIdAsync(int id, CurrentUser user);

    Task<WorkScheduleResponse> UpdateAsync(int id, SaveWorkScheduleRequest request, CurrentUser user);

    Task DeleteAsync(int id, CurrentUser user);
}
