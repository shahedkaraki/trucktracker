using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Zones;

public record CreateZoneDto(
    string Name,
    ZoneType Type,
    double Latitude,
    double Longitude,
    double RadiusMeters);

public record CreateDeliveryZoneDto(
    string Name,
    double Latitude,
    double Longitude,
    double RadiusMeters);

public record UpdateZoneDto(
    string Name,
    double Latitude,
    double Longitude,
    double RadiusMeters);

public record ZoneResponseDto(
    int Id,
    int? CustomerId,
    string? CustomerName,
    string Name,
    ZoneType Type,
    double Latitude,
    double Longitude,
    double RadiusMeters);
