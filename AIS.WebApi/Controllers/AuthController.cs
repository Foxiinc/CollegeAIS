using AIS.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIS.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _auth.LoginAsync(request);
        if (result.Success)
            return Ok(result.User);

        return StatusCode(result.StatusCode, new
        {
            message = result.Message,
            requiresCaptcha = result.RequiresCaptcha,
            captchaText = result.CaptchaText,
            lockoutSecondsRemaining = result.LockoutSecondsRemaining
        });
    }
}
