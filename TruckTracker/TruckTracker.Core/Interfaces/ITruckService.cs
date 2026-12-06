using TruckTracker.Core.DTOs.Trucks;
namespace TruckTracker.Core.Interfaces;

public interface ITruckService
{
    Task<List<TruckResponseDto>> GetAllAsync();
    Task<TruckResponseDto> GetByIdAsync(int id);
    Task<TruckResponseDto> CreateAsync(CreateTruckDto dto);
    Task UpdateAsync(int id, UpdateTruckDto dto);
    Task DeleteAsync(int id);
}