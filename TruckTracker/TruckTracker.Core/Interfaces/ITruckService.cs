using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Core.Interfaces;

public interface ITruckService
{
    Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery query);
    Task<TruckResponseDto> GetByIdAsync(int id);
    Task<TruckResponseDto> CreateAsync(CreateTruckDto dto);
    Task UpdateAsync(int id, UpdateTruckDto dto);
    Task DeleteAsync(int id);

    Task<string> UpdatePhotoAsync(int id,Stream content,string fileName,long length);
}