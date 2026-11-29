using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Users;

/// <summary>An account as the API shows it. The password hash is never included.</summary>
public record UserResponse
{
    public UserResponse(User user)
    {
        UserId = user.UserId;
        FirstName = user.FirstName;
        LastName = user.LastName;
        Email = user.Email;
        IsActive = user.IsActive;
        Roles = user.Roles;
    }

    public int UserId { get; }

    public string FirstName { get; }

    public string LastName { get; }

    public string Email { get; }

    public bool IsActive { get; }

    public IReadOnlyList<string> Roles { get; }
}
