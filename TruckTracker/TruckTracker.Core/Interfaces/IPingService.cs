using TruckTracker.Core.DTOs.Pings;

namespace TruckTracker.Core.Interfaces
{
    public interface IPingService
    {

        Task<PingResponseDto> RecordAsync(int tripId, int driverId, CreatePingDto dto);
        Task<List<PingResponseDto>> GetForTripAsync(int tripId);
        Task<TripReplayDto> GetReplayAsync(int tripId);
    }
}
