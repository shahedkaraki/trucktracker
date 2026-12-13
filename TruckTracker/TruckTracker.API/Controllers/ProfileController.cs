
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Interfaces;
using TruckTracker.API.Extensions;
using TruckTracker.Core.Storage;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController(
    IUserService users,
    IImageService images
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

        await users.UpdateProfilePhotoAsync(
            userId,
            photo.OpenReadStream(),
            photo.FileName,
            photo.ContentType
        );

        return Ok(new
        {
            Message = "Profile photo uploaded successfully."
        });
    }

}
