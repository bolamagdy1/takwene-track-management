using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Takwene.Application.Auth;

namespace Takwene.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(IAuthService auth, IValidator<LoginRequest> validator) : ControllerBase
{
    /// <summary>Exchange demo credentials for a JWT (rate-limited to 5 attempts/minute per IP).</summary>
    [HttpPost("token")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Token(LoginRequest request, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        var token = auth.Login(request);
        if (token is null)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid username or password.");

        return Ok(token);
    }
}
