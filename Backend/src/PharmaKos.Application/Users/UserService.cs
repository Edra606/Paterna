using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Application.Users;

public class UserService(
    IUserRepository users,
    UserAccountFactory accounts,
    IPasswordHasher passwordHasher,
    ITokenService tokens,
    IUnitOfWork unitOfWork) : IUserService
{
    public async Task<UserResponse> RegisterAsync(RegisterUserRequest request)
    {
        var user = await accounts.CreateAsync(request, RoleNames.Customer);

        users.Add(user);
        await unitOfWork.SaveChangesAsync();

        return new UserResponse(user);
    }

    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            throw new AuthenticationFailedException("Email and password are required");
        }

        var user = await users.FindByEmailAsync(request.Email);

        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AuthenticationFailedException("Invalid email or password");
        }

        return new LoginResult(
            tokens.CreateAccessToken(user),
            tokens.CreateRefreshToken(user),
            new UserResponse(user));
    }

    public async Task<string> RefreshAsync(string? refreshToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            throw new AuthenticationFailedException("Refresh token is required");
        }

        var userId = await tokens.ReadRefreshTokenAsync(refreshToken);
        var user = userId is null ? null : await users.FindByIdAsync(userId.Value);

        if (user is null || !user.IsActive)
        {
            throw new AuthenticationFailedException("Invalid refresh token");
        }

        return tokens.CreateAccessToken(user);
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync()
    {
        var all = await users.ListAsync();

        return all.Select(user => new UserResponse(user)).ToList();
    }

    public async Task<UserResponse> GetByIdAsync(int id) => new(await FindAsync(id));

    public async Task<UserResponse> UpdateAsync(int id, UpdateUserRequest request)
    {
        var user = await FindAsync(id);

        await accounts.EnsureEmailIsFreeAsync(request.Email, user.UserId);

        user.UpdateDetails(request.FirstName, request.LastName, request.Email);
        await unitOfWork.SaveChangesAsync();

        return new UserResponse(user);
    }

    public async Task DeleteAsync(int id)
    {
        users.Remove(await FindAsync(id));
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<User> FindAsync(int id) =>
        await users.FindByIdAsync(id) ?? throw new NotFoundException("User not found");
}
