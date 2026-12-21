using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Auth;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Interfaces;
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