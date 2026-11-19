namespace PharmaKos.Application.Users;

public record LoginResult(string AccessToken, string RefreshToken, UserResponse User);
