using TruckTracker.Core.DTOs.Live;

namespace TruckTracker.Core.Interfaces;

public interface ILiveMapService
{
    Task<List<LiveTruckDto>> GetTrucksInTransitAsync();
}
