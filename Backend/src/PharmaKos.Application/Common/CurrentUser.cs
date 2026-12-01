using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Common;

/// <summary>The signed-in user who sent the request, as described by their access token.</summary>
public sealed record CurrentUser(int UserId, IReadOnlyCollection<string> Roles)
{
    public bool IsAdmin => Roles.Contains(RoleNames.Admin);

    public bool IsPharmacy => Roles.Contains(RoleNames.Pharmacy);

    public bool IsCustomer => Roles.Contains(RoleNames.Customer);
}
