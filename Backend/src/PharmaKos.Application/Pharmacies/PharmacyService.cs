using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Branches;
using PharmaKos.Application.Common;
using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Pharmacies;

public class PharmacyService(
    IPharmacyRepository pharmacies,
    UserAccountFactory accounts,
    IUnitOfWork unitOfWork) : IPharmacyService
{
    private const string DefaultBranchName = "Main Branch";

    public async Task<PharmacyRegistrationResult> RegisterAsync(RegisterPharmacyRequest request)
    {
        if (request.Branches is not { Count: > 0 })
        {
            throw new ValidationException("At least one branch is required");
        }

        if (request.LicenseId is not { } licenseId || string.IsNullOrWhiteSpace(request.BusinessNumber))
        {
            throw new ValidationException("License ID and business number are required");
        }

        if (await pharmacies.FindByIdAsync(licenseId) is not null)
        {
            throw new ConflictException("This license ID is already registered");
        }

        var owner = await accounts.CreateAsync(request, RoleNames.Pharmacy);
        var location = string.IsNullOrWhiteSpace(request.Location)
            ? request.Branches[0].Address
            : request.Location;

        var pharmacy = new Pharmacy(licenseId, owner, request.PharmacyName, request.BusinessNumber, location);

        foreach (var branch in request.Branches)
        {
            pharmacy.OpenBranch(
                string.IsNullOrWhiteSpace(branch.BranchName) ? DefaultBranchName : branch.BranchName,
                branch.Address,
                branch.PhoneNumber ?? branch.Phone);
        }

        pharmacies.Add(pharmacy);
        await unitOfWork.SaveChangesAsync();

        return new PharmacyRegistrationResult(
            new UserResponse(owner),
            new PharmacyResponse(pharmacy),
            pharmacy.Branches.Select(branch => new BranchResponse(branch)).ToList());
    }

    public async Task<IReadOnlyList<PharmacyResponse>> GetAllAsync()
    {
        var all = await pharmacies.ListAsync();

        return all.Select(pharmacy => new PharmacyResponse(pharmacy)).ToList();
    }

    public async Task<PharmacyResponse> GetByIdAsync(int licenseId) => new(await FindAsync(licenseId));

    public async Task<PharmacyResponse> UpdateAsync(int licenseId, UpdatePharmacyRequest request, CurrentUser user)
    {
        var pharmacy = await FindAsync(licenseId);

        if (!user.IsAdmin && !pharmacy.IsOwnedBy(user.UserId))
        {
            throw new AccessDeniedException("You can only change your own pharmacy");
        }

        pharmacy.UpdateDetails(request.Name, request.BusinessNumber, request.Logo, request.Location);
        await unitOfWork.SaveChangesAsync();

        return new PharmacyResponse(pharmacy);
    }

    public async Task DeleteAsync(int licenseId)
    {
        pharmacies.Remove(await FindAsync(licenseId));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Pharmacy> FindAsync(int licenseId) =>
        await pharmacies.FindByIdAsync(licenseId) ?? throw new NotFoundException("Pharmacy not found");
}
