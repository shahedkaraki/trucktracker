using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

/// <summary>
/// Provides extension methods for mapping Truck entities
/// to their corresponding response DTOs.
/// </summary>
public static class TruckMappingExtensions
{
    /// <summary>
    /// Converts a Truck entity into a TruckResponseDto.
    /// </summary>
    public static TruckResponseDto ToDto(this Truck truck)
    {
        return new TruckResponseDto(
            truck.Id,
            truck.PlateNumber,
            truck.Model,
            truck.CapacityTons,
            truck.Status,
            truck.PhotoUrl
        );
    }
}