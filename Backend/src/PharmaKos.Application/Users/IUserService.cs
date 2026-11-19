namespace PharmaKos.Application.Users;

public interface IUserService
{
    Task<UserResponse> RegisterAsync(RegisterUserRequest request);

    Task<LoginResult> LoginAsync(LoginRequest request);

    /// <summary>Returns a new access token for a valid refresh token.</summary>
    Task<string> RefreshAsync(string? refreshToken);

    Task<IReadOnlyList<UserResponse>> GetAllAsync();

    Task<UserResponse> GetByIdAsync(int id);

    Task<UserResponse> UpdateAsync(int id, UpdateUserRequest request);

    Task DeleteAsync(int id);
}
