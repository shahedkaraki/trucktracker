using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface ITrackingRepository
{
    // Retrieves a trip with its ordered/related stops and zones by public tracking token.
    Task<Trip?> GetByTokenAsync(string token);

    // Returns the most recent recorded GPS ping for the specified trip.
    Task<PublicPositionDto?> GetLastPositionAsync(int tripId);
}