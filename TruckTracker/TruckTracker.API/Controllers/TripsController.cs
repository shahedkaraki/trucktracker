using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

/// <summary>
/// WHAT IS NEW (Day 3, FR-10): the first two trip endpoints. More are added to this same
/// controller on later days (assign, dispatch, close, cancel, list, details).
///
///   Method  URL                 What it does                                  Success   Errors
///   POST    /api/trips          create a trip with ordered stops (FR-10)      201       400, 401, 403, 404, 409
///   GET     /api/trips          paged list: search, filters, sorting (FR-13)  200       400, 401, 403
///   GET     /api/trips/{id}     get one trip with its stops                   200       401, 403, 404
///   GET     /api/trips/{id}/details  trip page: stops, alerts, route (FR-14)  200       401, 403, 404
///   PUT     /api/trips/{id}/assign    assign a truck and a driver (FR-11)     200       400, 401, 403, 404, 409
///   POST    /api/trips/{id}/dispatch  Planned -> Dispatched (FR-12)           200       400, 401, 403, 404, 409
///   POST    /api/trips/{id}/close     Delivered -> Completed (FR-12)          200       400, 401, 403, 404
///   POST    /api/trips/{id}/cancel    Planned/Dispatched -> Cancelled (FR-12) 200       400, 401, 403, 404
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

    /// <summary>
    /// FR-13: the trip list. Every option comes from the query string and is optional, e.g.
    /// GET /api/trips?page=1&amp;pageSize=10&amp;search=trk&amp;status=Planned&amp;customerId=1&amp;driverId=3
    ///     &amp;truckId=2&amp;from=2026-12-01&amp;to=2026-12-31&amp;sortBy=reference&amp;desc=false
    /// Returns 200 with { items, page, pageSize, totalCount, totalPages }. pageSize is never above 50.
    /// Errors: 400 for a value of the wrong type (for example status=Foo or page=abc).
    /// [FromQuery] tells ASP.NET Core to fill the TripQuery record from the URL (Lecture 8).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<TripListItemDto>>> GetAll([FromQuery] TripQuery query) =>
        Ok(await trips.GetPagedAsync(query));

    /// <summary>
    /// FR-14: the trip page in ONE request: the trip with its stops and their arrival times, the
    /// truck plate and driver name, the alerts and the route travelled so far (pings, oldest first,
    /// to draw on the map). Returns 200 with a TripDetailsDto. Errors: 404 unknown trip.
    /// The route is declared as {id:int}/details so it never clashes with GET /api/trips/{id}.
    /// </summary>
    [HttpGet("{id:int}/details")]
    public async Task<ActionResult<TripDetailsDto>> GetDetails(int id) =>
        Ok(await trips.GetDetailsAsync(id));

    /// <summary>Get one trip by id, with its stops. Returns 404 if it does not exist.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TripResponseDto>> GetById(int id) =>
        Ok(await trips.GetByIdAsync(id));

    /// <summary>
    /// FR-11: assign an Available truck and an active driver to a Planned trip.
    /// Body: { "truckId": 1, "driverId": 2 }. Returns 200 with the updated trip.
    /// Errors: 400 wrong status / truck not Available / not an active driver, 404 unknown id,
    /// 409 truck or driver already on a Dispatched or InTransit trip.
    /// </summary>
    [HttpPut("{id:int}/assign")]
    public async Task<ActionResult<TripResponseDto>> Assign(int id, AssignTripRequest request) =>
        Ok(await trips.AssignAsync(id, request));

    /// <summary>
    /// FR-12: dispatch a Planned trip (Planned -> Dispatched). No body.
    /// Returns 200 with the updated trip. Errors: 400 not Planned or no truck/driver yet,
    /// 404 unknown trip, 409 truck or driver now busy.
    /// </summary>
    [HttpPost("{id:int}/dispatch")]
    public async Task<ActionResult<TripResponseDto>> Dispatch(int id) =>
        Ok(await trips.DispatchAsync(id));

    /// <summary>
    /// FR-12: close a Delivered trip (Delivered -> Completed). No body. The truck becomes Available
    /// again and the customer's tracking link works for 24 more hours.
    /// Returns 200 with the updated trip. Errors: 400 the trip is not Delivered, 404 unknown trip.
    /// </summary>
    [HttpPost("{id:int}/close")]
    public async Task<ActionResult<TripResponseDto>> Close(int id) =>
        Ok(await trips.CloseAsync(id));

    /// <summary>
    /// FR-12: cancel a Planned or Dispatched trip. Body: { "reason": "Customer asked to postpone" }.
    /// Returns 200 with the updated trip. Errors: 400 empty reason or the trip is in any other
    /// status (Completed and Cancelled are final), 404 unknown trip.
    /// </summary>
    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<TripResponseDto>> Cancel(int id, CancelTripRequest request) =>
        Ok(await trips.CancelAsync(id, request));
}
