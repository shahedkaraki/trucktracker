namespace TruckTracker.Core.DTOs.Reports;

public record TripReportRow(
    string Reference, string CustomerName, string TruckPlate, string DriverName,
    DateTime PlannedStart, DateTime ExpectedArrival,
    DateTime? StartedAt, DateTime? DeliveredAt,
    double DistanceKm, int AlertCount, string Status);
