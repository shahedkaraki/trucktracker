using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Core.Interfaces;

public interface ITruckService
{
    /// <summary>
    /// Retrieves trucks with pagination, search, filtering, and sorting.
    /// </summary>
    Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery query);
    Task<TruckResponseDto> GetByIdAsync(int id);
    Task<TruckResponseDto> CreateAsync(CreateTruckDto dto);
    Task UpdateAsync(int id, UpdateTruckDto dto);
    Task DeleteAsync(int id);

    /// <summary>
    /// Updates the photo associated with an existing truck.
    /// </summary>
    /// <param name="id">The unique identifier of the truck.</param>
    /// <param name="content">The uploaded image content.</param>
    /// <param name="fileName">The original name of the uploaded image.</param>
    /// <param name="length">The size of the uploaded image in bytes.</param>
    /// <returns>The URL of the uploaded truck photo.</returns>
    Task<string> UpdatePhotoAsync(int id,Stream content,string fileName,long length);
}