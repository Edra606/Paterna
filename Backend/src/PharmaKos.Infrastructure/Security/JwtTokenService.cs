using System.Globalization;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Security;

public class JwtTokenService(IOptions<JwtOptions> options) : ITokenService
{
    public const string UserIdClaim = "user_id";
    public const string RolesClaim = "roles";

    private readonly JsonWebTokenHandler _handler = new();
    private readonly JwtOptions _options = options.Value;

    /// <summary>The rules for accepting a token that was signed with the given secret.</summary>
    public static TokenValidationParameters CreateValidationParameters(string secret) => new()
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = CreateKey(secret),
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ClockSkew = TimeSpan.Zero,
        NameClaimType = UserIdClaim,
        RoleClaimType = RolesClaim
    };

    public string CreateAccessToken(User user)
    {
        var claims = new Dictionary<string, object>
        {
            [UserIdClaim] = user.UserId,
            [RolesClaim] = user.Roles.ToArray()
        };

        return CreateToken(claims, _options.AccessTokenSecret, TimeSpan.FromMinutes(_options.AccessTokenMinutes));
    }

    public string CreateRefreshToken(User user)
    {
        var claims = new Dictionary<string, object> { [UserIdClaim] = user.UserId };

        return CreateToken(claims, _options.RefreshTokenSecret, TimeSpan.FromDays(_options.RefreshTokenDays));
    }

    public async Task<int?> ReadRefreshTokenAsync(string refreshToken)
    {
        var result = await _handler.ValidateTokenAsync(
            refreshToken,
            CreateValidationParameters(_options.RefreshTokenSecret));

        return result.IsValid && result.Claims.TryGetValue(UserIdClaim, out var userId)
            ? Convert.ToInt32(userId, CultureInfo.InvariantCulture)
            : null;
    }

    private static SymmetricSecurityKey CreateKey(string secret) => new(Encoding.UTF8.GetBytes(secret));

    private string CreateToken(Dictionary<string, object> claims, string secret, TimeSpan lifetime)
    {
        var now = DateTime.UtcNow;

        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Claims = claims,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(lifetime),
            SigningCredentials = new SigningCredentials(CreateKey(secret), SecurityAlgorithms.HmacSha256)
        });
    }
}
