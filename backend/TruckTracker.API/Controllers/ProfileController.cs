using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Interfaces;
using TruckTracker.API.Extensions;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController(
    IUserService users
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<UserResponseDto>> GetProfile()
    {
        var userId = User.GetUserId();

        return Ok(await users.GetByIdAsync(userId));
    }

    [HttpPut]
    public async Task<ActionResult<UserResponseDto>> UpdateProfile(
        UpdateProfileDto dto)
    {
        var userId = User.GetUserId();

        return Ok(await users.UpdateProfileAsync(userId, dto));
    }

    [HttpPost("photo")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadProfilePhoto(
        IFormFile photo)
    {
        if (photo == null || photo.Length == 0)
            return BadRequest("Please select a photo.");

        var userId = User.GetUserId();

        await using var stream = photo.OpenReadStream();

        var photoUrl = await users.UpdateProfilePhotoAsync(
            userId,
            stream,
            photo.FileName,
            photo.Length
        );

        return Ok(new
        {
            Message = "Profile photo uploaded successfully.",
            PhotoUrl = photoUrl
        });
    }
}