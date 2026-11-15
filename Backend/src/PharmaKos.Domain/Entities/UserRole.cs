using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

/// <summary>Links a user to one of their roles.</summary>
public class UserRole : AuditableEntity
{
    private UserRole()
    {
    }

    internal UserRole(User user, Role role)
    {
        User = user;
        Role = role;
        RoleId = role.RoleId;
    }

    public int UserRoleId { get; private set; }

    public int UserId { get; private set; }

    public int RoleId { get; private set; }

    public User User { get; private set; } = null!;

    public Role Role { get; private set; } = null!;
}
