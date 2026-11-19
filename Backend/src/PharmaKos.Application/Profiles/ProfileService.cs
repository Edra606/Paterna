
using PharmaKos.Application.Abstractions;
using PharmaKos.Application.Common;
using PharmaKos.Application.Customers;
using PharmaKos.Application.Pharmacies;
using PharmaKos.Application.Pharmacists;
using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Profiles;

public class ProfileService(
    IUserRepository users,
    ICustomerRepository customers,
    IPharmacistRepository pharmacists,
    IPharmacyRepository pharmacies,
    IAdministratorRepository administrators,
    UserAccountFactory accounts,
    IUnitOfWork unitOfWork) : IProfileService
{
    public async Task<ProfileResponse> GetAsync(CurrentUser user) =>
        await BuildAsync(await FindAsync(user));

    public async Task<ProfileResponse> UpdateAsync(UpdateUserRequest request, CurrentUser user)
    {
        var account = await FindAsync(user);

        await accounts.EnsureEmailIsFreeAsync(request.Email, account.UserId);

        account.UpdateDetails(request.FirstName, request.LastName, request.Email);
        await unitOfWork.SaveChangesAsync();

        return await BuildAsync(account);
    }

    private async Task<User> FindAsync(CurrentUser user) =>
        await users.FindByIdAsync(user.UserId)
        ?? throw new NotFoundException("User not found");

    private async Task<ProfileResponse> BuildAsync(User account)
    {
        var customer = account.HasRole(RoleNames.Customer)
            ? await customers.FindByUserIdAsync(account.UserId)
            : null;

        var pharmacist = account.HasRole(RoleNames.Pharmacist)
            ? await pharmacists.FindByUserIdAsync(account.UserId)
            : null;

        var pharmacy = account.HasRole(RoleNames.Pharmacy)
            ? await pharmacies.FindByOwnerAsync(account.UserId)
            : null;

        var administrator = account.HasRole(RoleNames.Admin)
            ? await administrators.FindByUserIdAsync(account.UserId)
            : null;

        return new ProfileResponse(account)
        {
            Customer = customer is null ? null : new CustomerResponse(customer),
            Pharmacist = pharmacist is null ? null : new PharmacistResponse(pharmacist),
            Pharmacy = pharmacy is null ? null : new PharmacyResponse(pharmacy),
            Administrator = administrator is null
                ? null
                : new AdministratorDetails(
                    administrator.AdministratorId,
                    administrator.Department)
        };
    }
}
