using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Common;

/// <summary>
/// Decides who may manage a branch and everything in it: admins manage all branches,
/// and a pharmacy account manages its own.
/// </summary>
public class BranchAccessPolicy(IPharmacyRepository pharmacies, IBranchRepository branches)
{
    public async Task<Pharmacy> GetOwnPharmacyAsync(CurrentUser user)
    {
        if (!user.IsPharmacy)
        {
            throw new AccessDeniedException("Access denied");
        }

        return await pharmacies.FindByOwnerAsync(user.UserId)
            ?? throw new NotFoundException("Pharmacy not found");
    }

    public async Task<Branch> GetManagedBranchAsync(int branchId, CurrentUser user)
    {
        var branch = await branches.FindByIdAsync(branchId)
            ?? throw new NotFoundException("Branch not found");

        await EnsureCanManageAsync(branch, user);

        return branch;
    }

    public async Task EnsureCanManageAsync(Branch branch, CurrentUser user)
    {
        if (user.IsAdmin)
        {
            return;
        }

        var pharmacy = await GetOwnPharmacyAsync(user);

        if (!branch.BelongsTo(pharmacy))
        {
            throw new AccessDeniedException("You cannot access another pharmacy's branch");
        }
    }
}
