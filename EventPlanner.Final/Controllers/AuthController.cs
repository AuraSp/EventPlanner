using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventPlanner.Final.Controllers;

public record AuthRequest(string Username, string Password);

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        try
        {
            var user = await auth.Register(request.Username, request.Password);
            return StatusCode(201, new { user.Id, user.Username });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var user = await auth.Login(request.Username, request.Password);

        if (user == null)
            return Unauthorized();

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var identity = new ClaimsIdentity(
            claims, BearerTokenDefaults.AuthenticationScheme);

        return SignIn(
            new ClaimsPrincipal(identity),
            BearerTokenDefaults.AuthenticationScheme);
    }
}
