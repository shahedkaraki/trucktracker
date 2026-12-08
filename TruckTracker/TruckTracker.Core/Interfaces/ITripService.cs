using TruckTracker.Core.DTOs.Trips;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Contract for the trip business rules (Lecture 3). The controller only knows this
/// interface. The rules are written in Infrastructure/Services/TripService.cs.
/// Day 4 added AssignAsync and DispatchAsync. Later steps add CloseAsync, CancelAsync,
/// GetPagedAsync and GetDetailsAsync to this same interface.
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

    /// <summary>FR-10: validates the request, applies every creation rule and saves a new Planned trip.</summary>
    Task<TripResponseDto> CreateAsync(CreateTripRequest request);

    /// <summary>Returns one trip with its stops. Throws NotFoundException (404) if it does not exist.</summary>
    Task<TripResponseDto> GetByIdAsync(int id);
}
