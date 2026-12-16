using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

public static class TruckMappingExtensions
{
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