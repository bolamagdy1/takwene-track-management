namespace Takwene.Application.Auth;

public record LoginRequest(string Username, string Password);

public record TokenResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc);

/// <summary>Validates credentials and issues JWTs. Implemented in Infrastructure.</summary>
public interface IAuthService
{
    /// <returns>A token, or null when the credentials are invalid.</returns>
    TokenResponse? Login(LoginRequest request);
}
