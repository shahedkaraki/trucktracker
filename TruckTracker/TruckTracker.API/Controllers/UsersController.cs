using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.Admin)]
public class UsersController(IUserService users) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create(CreateUserDto dto)
    {
        var user = await users.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            user
        );
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponseDto>> GetById(int id) =>
        Ok(await users.GetByIdAsync(id));

    [HttpGet]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? role = null)
    {
        var result = await users.GetPagedAsync(page, pageSize, search, role);
        return Ok(result);
    }

    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> ChangeRole(int id, ChangeRoleDto dto)
    {
        var adminId = int.Parse(
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
         );

        await users.ChangeRoleAsync(adminId, id, dto);

        return NoContent();
    }

    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var adminId = int.Parse(
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        await users.SetActiveAsync(adminId, id, false);

        return NoContent();
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var adminId = int.Parse(
     User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
    );

        await users.SetActiveAsync(adminId, id, true);

        return NoContent();
    }
}