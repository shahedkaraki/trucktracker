using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories
{
    public interface IPingRepository
    {
        Task<LocationPing> CreateAsync(LocationPing ping);
        Task<List<PingResponseDto>> GetForTripAsync(int tripId);
        Task<List<TripStop>> GetOpenStopsAsync(int tripId);
        Task<bool> TripExistsAsync(int tripId);
        Task SaveChangesAsync();
         Task<Trip?> GetTripForReplayAsync(int tripId);
        Task<List<ReplayPointDto>> GetReplayPointsAsync(int tripId);
        Task<List<ReplayAlertDto>> GetReplayAlertsAsync(int tripId);

    }
}
