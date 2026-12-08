using PharmaKos.Application.Abstractions;

namespace PharmaKos.Infrastructure.Security;

/// <summary>Uses the same algorithm as the old Node backend, so existing passwords keep working.</summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 10;

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
