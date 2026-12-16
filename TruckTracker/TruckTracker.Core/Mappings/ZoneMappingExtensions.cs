using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

public static class ZoneMappingExtensions
{
    public static ZoneResponseDto ToDto(this Zone zone) =>
        new(
            zone.Id,
            zone.CustomerId,
            zone.Customer?.Name,
            zone.Name,
            zone.Type,
            zone.Latitude,
            zone.Longitude,
            zone.RadiusMeters);
}
