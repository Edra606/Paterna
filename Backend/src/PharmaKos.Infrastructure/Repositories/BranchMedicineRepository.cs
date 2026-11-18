using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class BranchMedicineRepository(PharmaKosDbContext context) : Repository<BranchMedicine>(context), IBranchMedicineRepository
{
    protected override IQueryable<BranchMedicine> Query => Context.Set<BranchMedicine>()
        .Include(branchMedicine => branchMedicine.Branch)
        .ThenInclude(branch => branch.Pharmacy)
        .Include(branchMedicine => branchMedicine.Medicine)
        .ThenInclude(medicine => medicine.Category);

    protected override Expression<Func<BranchMedicine, int>> Id => branchMedicine => branchMedicine.Id;

    public Task<IReadOnlyList<BranchMedicine>> ListByPharmacyAsync(int pharmacyId) =>
        ListAsync(branchMedicine => branchMedicine.Branch.PharmacyId == pharmacyId);

    public Task<IReadOnlyList<BranchMedicine>> ListByBranchAsync(int branchId) =>
        ListAsync(branchMedicine => branchMedicine.BranchId == branchId);

    public Task<bool> ExistsAsync(int branchId, int medicineId) =>
        Context.BranchMedicines.AnyAsync(branchMedicine =>
            branchMedicine.BranchId == branchId && branchMedicine.MedicineId == medicineId);
}
