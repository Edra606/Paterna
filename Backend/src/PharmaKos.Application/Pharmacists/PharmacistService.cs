using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Common;
using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Pharmacists;

public class PharmacistService(
    IPharmacistRepository pharmacists,
    IUserRepository users,
    UserAccountFactory accounts,
    BranchAccessPolicy branchAccess,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork) : IPharmacistService
{
    public async Task<PharmacistResponse> CreateAsync(CreatePharmacistRequest request, CurrentUser user)
    {
        var status = ParseStatus(request.Status) ?? PharmacistStatus.Pending;
        var branch = request.BranchId is { } branchId
            ? await branchAccess.GetManagedBranchAsync(branchId, user)
            : null;

        var account = await accounts.CreateAsync(request, RoleNames.Pharmacist, request.IsActive ?? true);
        var pharmacist = new Pharmacist(account, branch, status);

        pharmacists.Add(pharmacist);
        await unitOfWork.SaveChangesAsync();

        return new PharmacistResponse(pharmacist);
    }

    public async Task<IReadOnlyList<PharmacistResponse>> GetAllAsync(CurrentUser user)
    {
        IReadOnlyList<Pharmacist> visible;

        if (user.IsAdmin)
        {
            visible = await pharmacists.ListAsync();
        }
        else
        {
            var pharmacy = await branchAccess.GetOwnPharmacyAsync(user);
            visible = await pharmacists.ListForPharmacyAsync(pharmacy.LicenseId);
        }

        return visible.Select(pharmacist => new PharmacistResponse(pharmacist)).ToList();
    }

    public async Task<PharmacistResponse> GetByIdAsync(int id, CurrentUser user) =>
        new(await FindManagedAsync(id, user));

    public async Task<PharmacistResponse> UpdateAsync(int id, UpdatePharmacistRequest request, CurrentUser user)
    {
        var pharmacist = await FindManagedAsync(id, user);
        var status = ParseStatus(request.Status);

        await accounts.EnsureEmailIsFreeAsync(request.Email, pharmacist.UserId);

        if (request.BranchId is { } branchId)
        {
            pharmacist.AssignToBranch(await branchAccess.GetManagedBranchAsync(branchId, user));
        }

        pharmacist.User.UpdateDetails(request.FirstName, request.LastName, request.Email);
        pharmacist.User.SetActive(request.IsActive ?? pharmacist.User.IsActive);
        pharmacist.ChangeStatus(status ?? pharmacist.Status);

        if (!string.IsNullOrEmpty(request.Password))
        {
            pharmacist.User.ChangePassword(passwordHasher.Hash(request.Password));
        }

        await unitOfWork.SaveChangesAsync();

        return new PharmacistResponse(pharmacist);
    }

    public async Task DeleteAsync(int id)
    {
        var pharmacist = await FindAsync(id);

        // Deleting the account also deletes the pharmacist record.
        users.Remove(pharmacist.User);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Pharmacist> FindAsync(int id) =>
        await pharmacists.FindByIdAsync(id) ?? throw new NotFoundException("Pharmacist not found");

    /// <summary>A pharmacist without a branch can be managed by any pharmacy, so that one can take them on.</summary>
    private async Task<Pharmacist> FindManagedAsync(int id, CurrentUser user)
    {
        var pharmacist = await FindAsync(id);

        if (pharmacist.Branch is not null)
        {
            await branchAccess.EnsureCanManageAsync(pharmacist.Branch, user);
        }

        return pharmacist;
    }

    private static PharmacistStatus? ParseStatus(string? status) => status switch
    {
        null or "" => null,
        "pending" => PharmacistStatus.Pending,
        "approved" => PharmacistStatus.Approved,
        "rejected" => PharmacistStatus.Rejected,
        _ => throw new ValidationException("Status must be pending, approved or rejected")
    };
}
