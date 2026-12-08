using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Zones;

/// <summary>
/// Contains the data required to create a Warehouse or Restricted zone.
/// Delivery zones must be created through a customer's zones endpoint.
/// </summary>
public record CreateZoneDto(
    string Name,
    ZoneType Type,
    double Latitude,
    double Longitude,
    double RadiusMeters);

/// <summary>
/// Contains the data required to create a Delivery zone for a specific customer.
/// </summary>
public record CreateDeliveryZoneDto(
    string Name,
    double Latitude,
    double Longitude,
    double RadiusMeters);

/// <summary>
/// Contains the editable properties of an existing zone.
/// The zone type and customer association cannot be changed through this DTO.
/// </summary>
public record UpdateZoneDto(
    string Name,
    double Latitude,
    double Longitude,
    double RadiusMeters);

/// <summary>
/// Represents a zone returned by the API, including its optional customer details.
/// </summary>
public record ZoneResponseDto(
    int Id,
    int? CustomerId,
    string? CustomerName,
    string Name,
    ZoneType Type,
    double Latitude,
    double Longitude,
    double RadiusMeters);
