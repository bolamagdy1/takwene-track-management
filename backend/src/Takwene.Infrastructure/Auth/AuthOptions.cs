using System.ComponentModel.DataAnnotations;

namespace Takwene.Infrastructure.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required] public string Issuer { get; set; } = string.Empty;
    [Required] public string Audience { get; set; } = string.Empty;

    /// <summary>HMAC-SHA256 signing key, at least 32 bytes. Never commit it — use user-secrets or env vars.</summary>
    [Required, MinLength(32)] public string Key { get; set; } = string.Empty;

    [Range(1, 1440)] public int ExpiryMinutes { get; set; } = 60;
}

public class AuthUsersOptions
{
    public const string SectionName = "Auth";

    public List<AuthUser> Users { get; set; } = [];
}

public class AuthUser
{
    public string Username { get; set; } = string.Empty;

    /// <summary>PBKDF2 hash produced by <see cref="PasswordHasher.Hash"/>. Plaintext passwords are never stored.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Editor";
}
