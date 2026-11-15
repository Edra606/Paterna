using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

public class Role : AuditableEntity
{
    private Role()
    {
    }

    public Role(string roleName)
    {
        RoleName = Guard.Required(roleName, "Role name", 50);
    }

    public int RoleId { get; private set; }

    public string RoleName { get; private set; } = string.Empty;
}
