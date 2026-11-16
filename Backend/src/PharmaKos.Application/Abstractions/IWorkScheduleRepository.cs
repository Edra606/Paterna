using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IWorkScheduleRepository : IRepository<WorkSchedule>
{
    Task<IReadOnlyList<WorkSchedule>> ListByPharmacyAsync(int pharmacyId);

    Task<IReadOnlyList<WorkSchedule>> ListByBranchAsync(int branchId);
}
