using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TruckTracker.API.RateLimiting;
using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/track")]
[AllowAnonymous]
[EnableRateLimiting(RateLimits.PublicTracking)]
public class TrackingController(ITrackingService tracking) : ControllerBase
{
    [HttpGet("{token}")]
    public async Task<ActionResult<PublicTrackingDto>> Get(string token) =>
        Ok(await tracking.GetAsync(token));
}