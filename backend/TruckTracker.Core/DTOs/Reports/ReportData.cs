using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Reports;

public record ReportTripData(
    int Id,
    string Reference,
    string CustomerName,
    string TruckPlate,
    string DriverName,
    DateTime PlannedStart,
    DateTime ExpectedArrival,
    DateTime? StartedAt,
    DateTime? DeliveredAt,
    TripStatus Status,
    int AlertCount);

public record ReportPoint(int TripId, double Latitude, double Longitude);