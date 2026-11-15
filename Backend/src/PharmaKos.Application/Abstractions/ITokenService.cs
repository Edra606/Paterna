using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface ITokenService
{
    string CreateAccessToken(User user);

    string CreateRefreshToken(User user);

    /// <summary>Returns the user ID inside a refresh token, or null if the token is invalid or expired.</summary>
    Task<int?> ReadRefreshTokenAsync(string refreshToken);
}
