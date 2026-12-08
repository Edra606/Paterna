using System.Text;

namespace PharmaKos.Infrastructure.Security;

/// <summary>The "Jwt" section of the configuration.</summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";

    private const int MinimumSecretBytes = 32;

    public string AccessTokenSecret { get; set; } = string.Empty;

    public string RefreshTokenSecret { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 7;

    public bool HasValidSecrets() =>
        IsLongEnough(AccessTokenSecret) &&
        IsLongEnough(RefreshTokenSecret) &&
        AccessTokenSecret != RefreshTokenSecret;

    private static bool IsLongEnough(string secret) => Encoding.UTF8.GetByteCount(secret) >= MinimumSecretBytes;
}
