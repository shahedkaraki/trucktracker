namespace TruckTracker.Core.DTOs.Reports;

// One line of the FR-28 report. On day 8 these rows come from the database.
public record TripReportRow(
    string Reference, string CustomerName, string TruckPlate, string DriverName,
    DateTime PlannedStart, DateTime ExpectedArrival,
    DateTime? StartedAt, DateTime? DeliveredAt,
    double DistanceKm, int AlertCount, string Status);
