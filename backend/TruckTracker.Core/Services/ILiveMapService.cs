using TruckTracker.Core.DTOs.Live;

namespace TruckTracker.Core.Services;

public interface ILiveMapService
{
    Task<List<LiveTruckDto>> GetTrucksInTransitAsync();
}
