using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/track")]
// Public tracking endpoint is intentionally accessible without authentication (FR-23).
[AllowAnonymous]
public class TrackingController(ITrackingService tracking) : ControllerBase
{
    [HttpGet("{token}")]
    public async Task<ActionResult<PublicTrackingDto>> Get(string token) =>
        Ok(await tracking.GetAsync(token));
}