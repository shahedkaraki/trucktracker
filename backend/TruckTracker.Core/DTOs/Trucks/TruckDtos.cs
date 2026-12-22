using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Trucks;

public record CreateTruckDto(
    string PlateNumber,
    string Model,
    decimal CapacityTons
);

public record UpdateTruckDto(
    string PlateNumber,
    string Model,
    decimal CapacityTons,
    TruckStatus Status
);

public record TruckResponseDto(
    int Id,
    string PlateNumber,
    string Model,
    decimal CapacityTons,
    TruckStatus Status,
    string? PhotoUrl
);
