using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Contract for the trip business rules (Lecture 3). The controller only knows this
/// interface. The rules are written in Infrastructure/Services/TripService.cs.
/// Day 4 added AssignAsync and DispatchAsync, Day 5 added CloseAsync and CancelAsync, Day 6
/// added GetPagedAsync (the list), Day 7 added GetDetailsAsync (the trip page).
/// </summary>
public interface ITripService
{
    /// <summary>
    /// FR-11: assigns an Available truck and an active driver to a Planned trip.
    /// 400 wrong trip status / truck not Available / user is not an active driver, 404 unknown
    /// trip, truck or user, 409 the truck or the driver is already on a Dispatched or InTransit trip.
    /// </summary>
    Task<TripResponseDto> AssignAsync(int tripId, AssignTripRequest request);

    /// <summary>
    /// FR-12: moves a Planned trip to Dispatched. The truck and the driver must already be
    /// assigned (400 otherwise) and still free (409). Dispatching twice is a 400.
    /// </summary>
    Task<TripResponseDto> DispatchAsync(int tripId);

    /// <summary>
    /// FR-12: Delivered -> Completed (brief section 5.1). Sets CompletedAt (the customer's tracking
    /// link works for 24 hours after it) and puts the trip's truck back to Available.
    /// 400 if the trip is not Delivered (Completed and Cancelled are final), 404 unknown trip.
    /// </summary>
    Task<TripResponseDto> CloseAsync(int tripId);

    /// <summary>
    /// FR-12: Planned or Dispatched -> Cancelled (brief section 5.1). A reason is required and is
    /// saved in Trip.CancelReason. 400 empty/too long reason or any other status (an InTransit,
    /// Delivered, Completed or already Cancelled trip cannot be cancelled), 404 unknown trip.
    /// </summary>
    Task<TripResponseDto> CancelAsync(int tripId, CancelTripRequest request);

    /// <summary>
    /// FR-13: one page of the trip list with search, filters and sorting (see TripQuery).
    /// Never throws for an out-of-range page or pageSize: they are corrected (page at least 1,
    /// pageSize between 1 and 50).
    /// </summary>
    Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery query);

    /// <summary>
    /// FR-14: everything the trip page shows in one call: the trip with its ordered stops (and their
    /// arrival times), the truck plate and driver name, the trip's alerts and the route travelled so
    /// far (the saved pings, oldest first). Throws NotFoundException (404) if the trip does not exist.
    /// </summary>
    Task<TripDetailsDto> GetDetailsAsync(int id);

    /// <summary>FR-10: validates the request, applies every creation rule and saves a new Planned trip.</summary>
    Task<TripResponseDto> CreateAsync(CreateTripRequest request);

    /// <summary>Returns one trip with its stops. Throws NotFoundException (404) if it does not exist.</summary>
    Task<TripResponseDto> GetByIdAsync(int id);
}
