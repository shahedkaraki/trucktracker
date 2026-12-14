using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.API.Extensions;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

    [ApiController]
    public class PingsController(IPingService service) : ControllerBase
    {
    // POST /api/driver/trips/{tripId}/pings | Driver (own InTransit trip) | 201 Created | 400, 401, 403, 404
    [HttpPost("api/driver/trips/{tripId:int}/pings")]
        [Authorize(Roles = Roles.Driver)]
        public async Task<ActionResult<PingResponseDto>> Record(int tripId, CreatePingDto dto) =>
StatusCode(201, await service.RecordAsync(tripId, User.GetUserId(), dto));

    // GET /api/trips/{tripId}/pings | Dispatcher, Admin | 200 OK | 401, 403, 404
    [HttpGet("api/trips/{tripId:int}/pings")]
        [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
        public async Task<ActionResult<List<PingResponseDto>>> GetForTrip(int tripId) =>
 Ok(await service.GetForTripAsync(tripId));
    }


    
