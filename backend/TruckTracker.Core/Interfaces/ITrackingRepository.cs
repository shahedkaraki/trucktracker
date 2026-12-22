using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface ITrackingRepository
{
    Task<Trip?> GetByTokenAsync(string token);

    Task<PublicPositionDto?> GetLastPositionAsync(int tripId);
}