using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface ITrackingRepository
{
    Task<Trip?> GetByTokenAsync(string token);

    Task<PublicPositionDto?> GetLastPositionAsync(int tripId);
}