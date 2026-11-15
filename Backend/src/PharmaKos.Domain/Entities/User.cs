using PharmaKos.Domain.Common;

namespace PharmaKos.Domain.Entities;

/// <summary>A login account. What the person does in the system is described by a <see cref="UserProfile"/>.</summary>
public class User : AuditableEntity
{
    private readonly List<UserRole> _userRoles = [];

    private User()
    {
    }

    public User(string? firstName, string? lastName, string? email, string passwordHash, bool isActive = true)
    {
        FirstName = Guard.Required(firstName, "First name", 100);
        LastName = Guard.Required(lastName, "Last name", 100);
        Email = Guard.Email(email);
        PasswordHash = passwordHash;
        IsActive = isActive;
    }

    public int UserId { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public IReadOnlyCollection<UserRole> UserRoles => _userRoles;

    public IReadOnlyList<string> Roles => _userRoles.Select(userRole => userRole.Role.RoleName).ToList();

    public bool HasRole(string roleName) => Roles.Contains(roleName);

    public void AssignRole(Role role)
    {
        if (!HasRole(role.RoleName))
        {
            _userRoles.Add(new UserRole(this, role));
        }
    }

    /// <summary>Changes the personal details. A null value keeps the current one.</summary>
    public void UpdateDetails(string? firstName, string? lastName, string? email)
    {
        FirstName = Guard.Required(firstName ?? FirstName, "First name", 100);
        LastName = Guard.Required(lastName ?? LastName, "Last name", 100);
        Email = Guard.Email(email ?? Email);
    }

    public void ChangePassword(string passwordHash) => PasswordHash = passwordHash;

    public void SetActive(bool isActive) => IsActive = isActive;
}
