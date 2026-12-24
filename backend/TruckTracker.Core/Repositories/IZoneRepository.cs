using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface IZoneRepository
{
    Task<PagedResult<ZoneResponseDto>> GetPagedAsync(ZoneQuery query);
    Task<List<Zone>> GetForCustomerAsync(int customerId);
    Task<Zone?> GetByIdAsync(int id);
    Task<bool> CustomerExistsAsync(int customerId);
    Task<Zone> CreateAsync(Zone zone);
    Task UpdateAsync(Zone zone);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsUsedInTripsAsync(int zoneId);
}
