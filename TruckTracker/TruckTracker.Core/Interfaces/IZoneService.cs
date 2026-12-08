
using TruckTracker.Core.DTOs.Zones;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Defines the business operations for managing zones, including standalone
/// zones, customer-specific Delivery zones, and zone associations with trips.
/// </summary>
public interface IZoneService
{
    Task<List<ZoneResponseDto>> GetAllAsync();
    Task<List<ZoneResponseDto>> GetForCustomerAsync(int customerId);
    Task<ZoneResponseDto> GetByIdAsync(int id);
    Task<ZoneResponseDto> CreateAsync(CreateZoneDto dto);
    Task<ZoneResponseDto> CreateForCustomerAsync(int customerId, CreateDeliveryZoneDto dto);
    Task UpdateAsync(int id, UpdateZoneDto dto);
    Task DeleteAsync(int id);
}
