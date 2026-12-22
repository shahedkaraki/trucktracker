using TruckTracker.Core.DTOs.Live;

namespace TruckTracker.Core.Interfaces;

public interface ILiveMapRepository
{
    Task<List<LiveTruckDto>> GetTrucksInTransitAsync();
}
