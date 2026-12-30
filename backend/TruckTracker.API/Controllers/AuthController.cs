using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Auth;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Services;
using System.Security.Claims;
using TruckTracker.API.Extensions;
using Microsoft.AspNetCore.RateLimiting;
using TruckTracker.API.RateLimiting;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IAuthService auth,
    IUserService users
) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto) =>
        Ok(await auth.LoginAsync(dto));

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        await auth.RegisterAsync(dto);

        return Ok(new
        {
            message = "Registration successful. You can now log in."
        });
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDto dto)
    {
        await auth.ForgotPasswordAsync(dto);

        return Ok(new
        {
            message = "If an account with that email exists, a password reset link has been sent."
        });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequestDto dto)
    {
        await auth.ResetPasswordAsync(dto);

        return Ok(new
        {
            message = "Your password has been reset successfully. You can now log in."
        });
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        id = User.GetUserId(),
        name = User.Identity!.Name,
        role = User.FindFirstValue(ClaimTypes.Role)
    });

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        await users.ChangePasswordAsync(User.GetUserId(), dto);

        return NoContent();
    }
}