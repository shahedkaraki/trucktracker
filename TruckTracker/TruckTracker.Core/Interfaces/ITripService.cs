using TruckTracker.Core.DTOs.Trips;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Contract for the trip business rules (Lecture 3). The controller only knows this
/// interface. The rules are written in Infrastructure/Services/TripService.cs.
/// Later steps add AssignAsync, DispatchAsync, CloseAsync, CancelAsync, GetPagedAsync
/// and GetDetailsAsync to this same interface.
/// </summary>
public interface ITripService
{
    /// <summary>FR-10: validates the request, applies every creation rule and saves a new Planned trip.</summary>
    Task<TripResponseDto> CreateAsync(CreateTripRequest request);

    /// <summary>Returns one trip with its stops. Throws NotFoundException (404) if it does not exist.</summary>
    Task<TripResponseDto> GetByIdAsync(int id);
}
