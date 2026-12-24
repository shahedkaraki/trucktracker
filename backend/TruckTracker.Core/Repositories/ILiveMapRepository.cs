using TruckTracker.Core.DTOs.Live;

namespace TruckTracker.Core.Repositories;

public interface ILiveMapRepository
{
    Task<List<LiveTruckDto>> GetTrucksInTransitAsync();
}
