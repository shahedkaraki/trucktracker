using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Core.Interfaces;

public interface ITruckService
{
    Task<List<TruckResponseDto>> GetAllAsync();
    /// <summary>
    /// Retrieves trucks with pagination, search, filtering, and sorting.
    /// </summary>
    Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery query);
    Task<TruckResponseDto> GetByIdAsync(int id);
    Task<TruckResponseDto> CreateAsync(CreateTruckDto dto);
    Task UpdateAsync(int id, UpdateTruckDto dto);
    Task DeleteAsync(int id);
}