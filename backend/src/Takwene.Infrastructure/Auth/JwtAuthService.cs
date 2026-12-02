using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Takwene.Application.Auth;

namespace Takwene.Infrastructure.Auth;

public class JwtAuthService(
    IOptions<JwtOptions> jwtOptions,
    IOptions<AuthUsersOptions> users,
    TimeProvider clock) : IAuthService
{
    // Verified against when the username is unknown so response time doesn't reveal which usernames exist.
    private static readonly string DummyHash = PasswordHasher.Hash(Guid.NewGuid().ToString());

    public TokenResponse? Login(LoginRequest request)
    {
        var user = users.Value.Users.FirstOrDefault(u =>
            string.Equals(u.Username, request.Username, StringComparison.OrdinalIgnoreCase));

        var valid = PasswordHasher.Verify(request.Password, user?.PasswordHash ?? DummyHash);
        if (user is null || !valid) return null;

        var jwt = jwtOptions.Value;
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(jwt.ExpiryMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("name", user.Username),
            new Claim("role", user.Role),
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, now, expires, credentials);
        return new TokenResponse(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expires);
    }
}
