namespace TruckTracker.Core.DTOs.Tracking;

// Public stop details exposed on the tracking link without internal IDs or sensitive data.
public record PublicStopDto(
    int Sequence,
    string ZoneName,
    double Latitude,
    double Longitude,
    DateTime? ArrivedAt);

// Latest known truck coordinates and timestamp for public tracking.
public record PublicPositionDto(
    double Latitude,
    double Longitude,
    DateTime RecordedAt);

// Top-level public tracking payload (FR-23); excludes driver, truck, and contact details.
public record PublicTrackingDto(
    string Reference,
    string Status,
    DateTime ExpectedArrival,
    PublicPositionDto? LastPosition,
    List<PublicStopDto> Stops);