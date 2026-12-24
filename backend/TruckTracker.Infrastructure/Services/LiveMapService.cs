using TruckTracker.Core.DTOs.Live;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;

namespace TruckTracker.Infrastructure.Services;

public class LiveMapService(ILiveMapRepository liveMap) : ILiveMapService
{
    public Task<List<LiveTruckDto>> GetTrucksInTransitAsync() => liveMap.GetTrucksInTransitAsync();
}
