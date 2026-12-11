using System.Text.Json.Serialization;
using PharmaKos.Application.Users;

namespace PharmaKos.Api.Contracts;

// The frontend uses camelCase for the two tokens and snake_case for everything else.

public record LoginResponse(
    string Message,
    [property: JsonPropertyName("accessToken")] string AccessToken,
    [property: JsonPropertyName("refreshToken")] string RefreshToken,
    UserResponse User);

public record RefreshTokenRequest
{
    [JsonPropertyName("refreshToken")]
    public string? RefreshToken { get; init; }
}

public record RefreshTokenResponse(
    [property: JsonPropertyName("accessToken")] string AccessToken);
