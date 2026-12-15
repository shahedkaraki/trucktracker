using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.API.Extensions;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.DriverTrips;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers
{
    [ApiController]
    [Route("api/driver/trips")]
    [Authorize(Roles = Roles.Driver)]
    public class DriverTripsController(IDriverTripService service) : ControllerBase
    {
        //Get driver trips 
        [HttpGet]
        public async Task<ActionResult<List<MyTripDto>>> GetMine() =>
         Ok(await service.GetMyTripsAsync(User.GetUserId()));

        [HttpPost("{tripId:int}/start")]
        public async Task<ActionResult> Start(int tripId)
        {
            await service.StartTripAsync(tripId, User.GetUserId());
            return NoContent();
        }

        [HttpPost("{tripId:int}/stops/{stopId:int}/proof")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ProofResultDto>> RecordProof(int tripId, int stopId,
    [FromForm] string receiverName, IFormFile photo)
        {
            await using var stream = photo.OpenReadStream();
            return Ok(await service.RecordProofAsync(tripId, stopId, User.GetUserId(),
                                                         receiverName, stream, photo.FileName, photo.Length));
        }
    }
}
