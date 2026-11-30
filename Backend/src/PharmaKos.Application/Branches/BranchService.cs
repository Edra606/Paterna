using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Common;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Branches;

public class BranchService(
    IBranchRepository branches,
    IPharmacyRepository pharmacies,
    BranchAccessPolicy branchAccess,
    IUnitOfWork unitOfWork) : IBranchService
{
    public async Task<BranchResponse> CreateAsync(SaveBranchRequest request, CurrentUser user)
    {
        var pharmacy = user.IsPharmacy
            ? await branchAccess.GetOwnPharmacyAsync(user)
            : await FindPharmacyAsync(
                request.PharmacyId ?? throw new ValidationException("Pharmacy is required"));

        // A branch works under the license of its pharmacy unless an admin gives it another one.
        var license = user.IsPharmacy ? pharmacy.LicenseId : request.License ?? pharmacy.LicenseId;

        var branch = new Branch(
            pharmacy,
            license,
            request.BranchName,
            request.Address,
            request.PhoneNumber,
            request.IsActive ?? true);

        branches.Add(branch);
        await unitOfWork.SaveChangesAsync();

        return new BranchResponse(branch);
    }

    public async Task<IReadOnlyList<BranchResponse>> GetAllAsync(CurrentUser user)
    {
        IReadOnlyList<Branch> visible;

        if (user.IsPharmacy && !user.IsAdmin)
        {
            var pharmacy = await branchAccess.GetOwnPharmacyAsync(user);
            visible = await branches.ListByPharmacyAsync(pharmacy.LicenseId);
        }
        else
        {
            visible = await branches.ListAsync();
        }

        return visible.Select(branch => new BranchResponse(branch)).ToList();
    }

    public async Task<BranchResponse> GetByIdAsync(int id, CurrentUser user)
    {
        var branch = await FindAsync(id);

        // Other roles may look at every branch, but a pharmacy only sees its own.
        if (user.IsPharmacy)
        {
            await branchAccess.EnsureCanManageAsync(branch, user);
        }

        return new BranchResponse(branch);
    }

    public async Task<BranchResponse> UpdateAsync(int id, SaveBranchRequest request, CurrentUser user)
    {
        var branch = await branchAccess.GetManagedBranchAsync(id, user);

        if (user.IsAdmin && request.PharmacyId is { } pharmacyId)
        {
            branch.MoveTo(await FindPharmacyAsync(pharmacyId));
        }

        branch.UpdateDetails(
            request.BranchName,
            request.License,
            request.Address,
            request.PhoneNumber,
            request.LicenseImage,
            request.IsActive);

        await unitOfWork.SaveChangesAsync();

        return new BranchResponse(branch);
    }

    public async Task DeleteAsync(int id)
    {
        branches.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Branch> FindAsync(int id) =>
        await branches.FindByIdAsync(id) ?? throw new NotFoundException("Branch not found");

    private async Task<Pharmacy> FindPharmacyAsync(int licenseId) =>
        await pharmacies.FindByIdAsync(licenseId) ?? throw new NotFoundException("Pharmacy not found");
}
