using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/trips")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class TripsController(ITripService trips) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TripResponseDto>> Create(CreateTripRequest request)
    {
        var trip = await trips.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = trip.Id }, trip);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TripListItemDto>>> GetAll([FromQuery] TripQuery query) =>
        Ok(await trips.GetPagedAsync(query));

    [HttpGet("{id:int}/details")]
    public async Task<ActionResult<TripDetailsDto>> GetDetails(int id) =>
        Ok(await trips.GetDetailsAsync(id));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TripResponseDto>> GetById(int id) =>
        Ok(await trips.GetByIdAsync(id));

    [HttpPut("{id:int}/assign")]
    public async Task<ActionResult<TripResponseDto>> Assign(int id, AssignTripRequest request) =>
        Ok(await trips.AssignAsync(id, request));

    [HttpPost("{id:int}/dispatch")]
    public async Task<ActionResult<TripResponseDto>> Dispatch(int id) =>
        Ok(await trips.DispatchAsync(id));

    [HttpPost("{id:int}/close")]
    public async Task<ActionResult<TripResponseDto>> Close(int id) =>
        Ok(await trips.CloseAsync(id));

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<TripResponseDto>> Cancel(int id, CancelTripRequest request) =>
        Ok(await trips.CancelAsync(id, request));
}
