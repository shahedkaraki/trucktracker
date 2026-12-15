using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Reports;

/// <summary>
/// Holds aggregated trip data and alert count retrieved for report generation.
/// </summary>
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

/// <summary>
/// Represents a single ordered GPS coordinate point belonging to a trip.
/// </summary>
public record ReportPoint(int TripId, double Latitude, double Longitude);