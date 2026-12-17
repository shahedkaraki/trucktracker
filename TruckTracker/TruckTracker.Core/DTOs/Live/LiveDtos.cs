namespace TruckTracker.Core.DTOs.Live;

public record LivePingDto(
    int TripId, string Reference, int? TruckId, string? TruckPlate,
    double Latitude, double Longitude, double SpeedKmh, DateTime RecordedAt);

public record LiveAlertDto(
    int Id, int TripId, string Type, string Message,
    double Latitude, double Longitude, DateTime CreatedAt);

public record LiveNotificationDto(string Title, string Message, string? Link);

public record LiveTruckDto(
    int TripId, string Reference, int? TruckId, string? TruckPlate,
    int? DriverId, string? DriverName,
    double? Latitude, double? Longitude, double? SpeedKmh, DateTime? LastUpdate,
    bool HasOpenAlert, DateTime ExpectedArrival);
