using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.Reports;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

/// <summary>
/// Entity Framework Core implementation of <see cref="IReportRepository"/>.
/// </summary>
public class ReportRepository(AppDbContext db) : IReportRepository
{
    public Task<List<ReportTripData>> GetTripsAsync(DateTime from, DateTime to) =>
        db.Trips
            .AsNoTracking()
            // Half-open range [from, to) prevents overlap across adjacent report periods.
            .Where(t => t.PlannedStart >= from && t.PlannedStart < to)
            .OrderBy(t => t.PlannedStart)
            .Select(t => new ReportTripData(
                t.Id,
                t.Reference,
                t.CustomerName,
                t.Truck != null ? t.Truck.PlateNumber : "-",
                t.Driver != null ? t.Driver.FullName : "-",
                t.PlannedStart,
                t.ExpectedArrival,
                t.StartedAt,
                t.DeliveredAt,
                t.Status,
                // Count alerts directly in SQL to avoid loading full alert entities.
                db.Alerts.Count(a => a.TripId == t.Id)))
            .ToListAsync();

    public Task<List<ReportPoint>> GetPointsAsync(List<int> tripIds) =>
        db.LocationPings
            .AsNoTracking()
            .Where(p => tripIds.Contains(p.TripId))
            // Order by trip and timestamp so consecutive points trace the actual path.
            .OrderBy(p => p.TripId)
            .ThenBy(p => p.RecordedAt)
            .Select(p => new ReportPoint(p.TripId, p.Latitude, p.Longitude))
            .ToListAsync();
}