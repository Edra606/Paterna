using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Users;

/// <summary>
/// Creates login accounts. Customers, pharmacists and pharmacies all register through here,
/// so the rules for emails, passwords and roles live in one place.
/// </summary>
public class UserAccountFactory(
    IUserRepository users,
    IRoleRepository roles,
    IPasswordHasher passwordHasher)
{
    /// <summary>Builds a new account. The caller adds it to a repository and saves it.</summary>
    public async Task<User> CreateAsync(RegisterUserRequest request, string roleName, bool isActive = true)
    {
        if (string.IsNullOrEmpty(request.Password))
        {
            throw new ValidationException("Password is required");
        }

        await EnsureEmailIsFreeAsync(request.Email);

        var role = await roles.FindByNameAsync(roleName)
            ?? throw new NotFoundException($"Role '{roleName}' does not exist in the database");

        var user = new User(
            request.FirstName,
            request.LastName,
            request.Email,
            passwordHasher.Hash(request.Password),
            isActive);

        user.AssignRole(role);

        return user;
    }

    /// <summary>Throws if the email belongs to someone other than the given user.</summary>
    public async Task EnsureEmailIsFreeAsync(string? email, int? exceptUserId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        var existing = await users.FindByEmailAsync(email.Trim());

        if (existing is not null && existing.UserId != exceptUserId)
        {
            throw new ConflictException("Email is already registered");
        }
    }
}
