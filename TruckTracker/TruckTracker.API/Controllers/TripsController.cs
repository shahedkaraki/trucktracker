using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

/// <summary>
/// WHAT IS NEW (Day 3, FR-10): the first two trip endpoints. More are added to this same
/// controller on later days (assign, dispatch, close, cancel, list, details).
///
///   Method  URL                 What it does                                  Success   Errors
///   POST    /api/trips          create a trip with ordered stops (FR-10)      201       400, 401, 403, 404, 409
///   GET     /api/trips/{id}     get one trip with its stops                   200       401, 403, 404
///
/// The controller is "thin" (Lecture 3/6): it receives the request, calls the service and
/// returns the result. There are no business rules and no try/catch here: the service throws,
/// and the GlobalExceptionHandler turns the exception into a 400/404/409.
///
/// Brief section 2 (permissions matrix): only a Dispatcher or an Admin can create and
/// manage trips, so the whole controller requires one of those roles. A request without a
/// token gets 401, and a Driver token gets 403 (Lecture 8).
///
/// HOW TO TRY IT IN SWAGGER: POST /api/auth/login, copy the token, click Authorize, paste it,
/// then call POST /api/trips. You need an active customer and zones first (customers and
/// zones come from Shahed's CRUD, or Appendix B test data in the trip track).
/// </summary>
[ApiController]
[Route("api/trips")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class TripsController(ITripService trips) : ControllerBase
{
    /// <summary>FR-10: create a trip. Returns 201 Created with the new trip and a Location header.</summary>
    [HttpPost]
    public async Task<ActionResult<TripResponseDto>> Create(CreateTripRequest request)
    {
        var trip = await trips.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = trip.Id }, trip);
    }

    /// <summary>Get one trip by id, with its stops. Returns 404 if it does not exist.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TripResponseDto>> GetById(int id) =>
        Ok(await trips.GetByIdAsync(id));
}
