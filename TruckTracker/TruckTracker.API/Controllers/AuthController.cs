using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Auth;
using TruckTracker.Core.Interfaces;
using System.Security.Claims;
using TruckTracker.API.Extensions;
namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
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
}
