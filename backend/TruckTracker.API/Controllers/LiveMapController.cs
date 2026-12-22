using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Live;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/live-map")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class LiveMapController(ILiveMapService liveMap) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LiveTruckDto>>> Get() =>
        Ok(await liveMap.GetTrucksInTransitAsync());
}
