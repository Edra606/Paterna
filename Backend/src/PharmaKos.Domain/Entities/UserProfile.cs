using PharmaKos.Domain.Common;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Domain.Entities;

/// <summary>
/// Base class for the kinds of people in the system: <see cref="Customer"/>, <see cref="Pharmacist"/>
/// and <see cref="Administrator"/>. Each one has a login account with the matching role.
/// </summary>
public abstract class UserProfile : AuditableEntity
{
    protected UserProfile()
    {
    }

    protected UserProfile(User user, string requiredRole)
    {
        if (!user.HasRole(requiredRole))
        {
            throw new ValidationException($"The account must have the {requiredRole} role");
        }

        User = user;
        UserId = user.UserId;
    }

    public int UserId { get; private set; }

    public User User { get; private set; } = null!;
}
