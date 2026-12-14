using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolestarArenden.Application.Auth;

namespace PolestarArenden.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth)
    {
        _auth = auth;
    }

    // US-4.1: logga in med e-post och lösenord, får en JWT.
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _auth.LoginAsync(request);
        if (result == null)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Fel e-post eller lösenord");
        }

        return Ok(result);
    }

    // Vem är inloggad och vilken roll.
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await _auth.GetMeAsync(User.GetUserId());
        return user == null ? Unauthorized() : Ok(user);
    }
}
