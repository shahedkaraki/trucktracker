using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.NetworkInformation;
using Microsoft.AspNetCore.RateLimiting;
using TruckTracker.API.Extensions;
using TruckTracker.API.RateLimiting;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

    [ApiController]
    public class PingsController(IPingService service) : ControllerBase
    {
    [HttpPost("api/driver/trips/{tripId:int}/pings")]
        [Authorize(Roles = Roles.Driver)]
        [EnableRateLimiting(RateLimits.Pings)]
        public async Task<ActionResult<PingResponseDto>> Record(int tripId, CreatePingDto dto) =>
         StatusCode(201, await service.RecordAsync(tripId, User.GetUserId(), dto));

    [HttpGet("api/trips/{tripId:int}/pings")]
        [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
        public async Task<ActionResult<List<PingResponseDto>>> GetForTrip(int tripId) =>
         Ok(await service.GetForTripAsync(tripId));

    [HttpGet("api/trips/{tripId:int}/replay")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<TripReplayDto>> GetReplay(int tripId) =>
Ok(await service.GetReplayAsync(tripId));
}

