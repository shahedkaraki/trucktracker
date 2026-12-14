using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces
{
    public interface IPingRepository
    {
        Task<LocationPing> CreateAsync(LocationPing ping);
        Task<List<PingResponseDto>> GetForTripAsync(int tripId);
       
    }
}
