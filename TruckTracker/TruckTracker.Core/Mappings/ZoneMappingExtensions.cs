using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

/// <summary>
/// Provides mapping methods for zone entities and response DTOs.
/// </summary>
public static class ZoneMappingExtensions
{
    /// <summary>
    /// Maps a zone entity to its response DTO, including its optional
    /// customer identifier and customer name.
    /// </summary>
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
