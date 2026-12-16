using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Core.Interfaces;

public interface IZoneService
{
    Task<PagedResult<ZoneResponseDto>> GetPagedAsync(ZoneQuery query);
    Task<List<ZoneResponseDto>> GetForCustomerAsync(int customerId);
    Task<ZoneResponseDto> GetByIdAsync(int id);
    Task<ZoneResponseDto> CreateAsync(CreateZoneDto dto);
    Task<ZoneResponseDto> CreateForCustomerAsync(int customerId, CreateDeliveryZoneDto dto);
    Task UpdateAsync(int id, UpdateZoneDto dto);
    Task DeleteAsync(int id);
}
