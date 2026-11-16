using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IBranchMedicineRepository : IRepository<BranchMedicine>
{
    Task<IReadOnlyList<BranchMedicine>> ListByPharmacyAsync(int pharmacyId);

    Task<IReadOnlyList<BranchMedicine>> ListByBranchAsync(int branchId);

    Task<bool> ExistsAsync(int branchId, int medicineId);
}
