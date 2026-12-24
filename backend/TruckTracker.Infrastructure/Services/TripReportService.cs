using TruckTracker.Core.DTOs.Reports;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;

namespace TruckTracker.Infrastructure.Services;

public class TripReportService(
    IReportRepository data,
    IGeoService geo,
    IReportService reports) : ITripReportService
{
    private const int MaxRangeDays = 366;

    public async Task<(byte[] Content, string ContentType, string FileName)> BuildAsync(
        DateTime? from, DateTime? to, string format)
    {
        if (from is null || to is null)
            throw new BadRequestException("from and to are required.");

        var fromUtc = NormalizeToUtc(from.Value);
        var toUtc = NormalizeToUtc(to.Value);

        ValidateInputs(fromUtc, toUtc, format);

        var trips = await data.GetTripsAsync(fromUtc, toUtc);
        var tripIds = trips.Select(t => t.Id).ToList();
        var points = await data.GetPointsAsync(tripIds);

        var pointsByTrip = points
            .GroupBy(p => p.TripId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var rows = trips
            .Select(t => MapToReportRow(t, pointsByTrip.GetValueOrDefault(t.Id)))
            .ToList();

        return format.Trim().ToLowerInvariant() switch
        {
            "excel" => (
                reports.BuildTripsExcel(rows),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "trip-report.xlsx"),
            "pdf" => (
                reports.BuildTripsPdf(rows, fromUtc, toUtc),
                "application/pdf",
                "trip-report.pdf"),
            _ => throw new BadRequestException("Format must be excel or pdf.")
        };
    }

    private static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();

    private static void ValidateInputs(DateTime from, DateTime to, string format)
    {
        if (to <= from)
            throw new BadRequestException("'to' must be after 'from'.");

        if ((to - from).TotalDays > MaxRangeDays)
            throw new BadRequestException("The range can be at most one year.");

        if (string.IsNullOrWhiteSpace(format))
            throw new BadRequestException("Format must be excel or pdf.");
    }

    private TripReportRow MapToReportRow(ReportTripData trip, List<ReportPoint>? tripPoints)
    {
        var distanceKm = Math.Round(CalculateDistanceKm(tripPoints), 1);

        return new TripReportRow(
            trip.Reference,
            trip.CustomerName,
            trip.TruckPlate,
            trip.DriverName,
            trip.PlannedStart,
            trip.ExpectedArrival,
            trip.StartedAt,
            trip.DeliveredAt,
            distanceKm,
            trip.AlertCount,
            trip.Status.ToString());
    }

    private double CalculateDistanceKm(List<ReportPoint>? points)
    {
        if (points is null || points.Count < 2)
            return 0;

        double totalMeters = 0;

        for (var i = 1; i < points.Count; i++)
        {
            var previous = points[i - 1];
            var current = points[i];

            totalMeters += geo.DistanceMeters(
                previous.Latitude, previous.Longitude,
                current.Latitude, current.Longitude);
        }

        return totalMeters / 1000.0;
    }
}