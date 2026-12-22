namespace TruckTracker.Core.DTOs.Tracking;

public record PublicStopDto(
    int Sequence,
    string ZoneName,
    double Latitude,
    double Longitude,
    DateTime? ArrivedAt);

public record PublicPositionDto(
    double Latitude,
    double Longitude,
    DateTime RecordedAt);

public record PublicTrackingDto(
    string Reference,
    string Status,
    DateTime ExpectedArrival,
    PublicPositionDto? LastPosition,
    List<PublicStopDto> Stops);