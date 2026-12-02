using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Common;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.BranchMedicines;

/// <summary>Admins and customers see the stock of every branch. A pharmacy sees and changes only its own.</summary>
public class BranchMedicineService(
    IBranchMedicineRepository branchMedicines,
    IMedicineRepository medicines,
    BranchAccessPolicy branchAccess,
    IUnitOfWork unitOfWork) : IBranchMedicineService
{
    public async Task<BranchMedicineResponse> CreateAsync(SaveBranchMedicineRequest request, CurrentUser user)
    {
        if (request.BranchId is not { } branchId ||
            request.MedicineId is not { } medicineId ||
            request.Quantity is not { } quantity)
        {
            throw new ValidationException("All fields are required");
        }

        var branch = await branchAccess.GetManagedBranchAsync(branchId, user);
        var medicine = await medicines.FindByIdAsync(medicineId)
            ?? throw new NotFoundException("Medicine not found");

        if (await branchMedicines.ExistsAsync(branchId, medicineId))
        {
            throw new ConflictException("This medicine already exists in this branch");
        }

        var branchMedicine = new BranchMedicine(branch, medicine, quantity);

        branchMedicines.Add(branchMedicine);
        await unitOfWork.SaveChangesAsync();

        return new BranchMedicineResponse(branchMedicine);
    }

    public async Task<IReadOnlyList<BranchMedicineResponse>> GetAllAsync(CurrentUser user)
    {
        if (CanSeeEveryBranch(user))
        {
            return ToResponses(await branchMedicines.ListAsync());
        }

        var pharmacy = await branchAccess.GetOwnPharmacyAsync(user);

        return ToResponses(await branchMedicines.ListByPharmacyAsync(pharmacy.LicenseId));
    }

    public async Task<IReadOnlyList<BranchMedicineResponse>> GetByBranchAsync(int branchId, CurrentUser user)
    {
        if (!CanSeeEveryBranch(user))
        {
            await branchAccess.GetManagedBranchAsync(branchId, user);
        }

        return ToResponses(await branchMedicines.ListByBranchAsync(branchId));
    }

    public async Task<BranchMedicineResponse> GetByIdAsync(int id, CurrentUser user)
    {
        var branchMedicine = CanSeeEveryBranch(user)
            ? await FindAsync(id)
            : await FindManagedAsync(id, user);

        return new BranchMedicineResponse(branchMedicine);
    }

    public async Task<BranchMedicineResponse> UpdateAsync(int id, SaveBranchMedicineRequest request, CurrentUser user)
    {
        var branchMedicine = await FindManagedAsync(id, user);

        branchMedicine.ChangeQuantity(request.Quantity ?? branchMedicine.Quantity);
        await unitOfWork.SaveChangesAsync();

        return new BranchMedicineResponse(branchMedicine);
    }

    public async Task DeleteAsync(int id, CurrentUser user)
    {
        branchMedicines.Remove(await FindManagedAsync(id, user));
        await unitOfWork.SaveChangesAsync();
    }

    private static bool CanSeeEveryBranch(CurrentUser user) => user.IsAdmin || user.IsCustomer;

    private static List<BranchMedicineResponse> ToResponses(IEnumerable<BranchMedicine> items) =>
        items.Select(item => new BranchMedicineResponse(item)).ToList();

    private async Task<BranchMedicine> FindAsync(int id) =>
        await branchMedicines.FindByIdAsync(id) ?? throw new NotFoundException("Branch medicine not found");

    private async Task<BranchMedicine> FindManagedAsync(int id, CurrentUser user)
    {
        var branchMedicine = await FindAsync(id);
        await branchAccess.EnsureCanManageAsync(branchMedicine.Branch, user);

        return branchMedicine;
    }
}
