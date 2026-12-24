using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;
using TruckTracker.Core.DTOs.Dashboard;

namespace TruckTracker.Infrastructure.Repositories;

public class DashboardRepository(AppDbContext db) : IDashboardRepository
{
    public Task<int> CountTrucksOnTheRoadAsync() =>
        db.Trips
            .Where(t => t.Status == TripStatus.InTransit && t.TruckId != null)
            .Select(t => t.TruckId)
            .Distinct()
            .CountAsync();

    public Task<int> CountTripsPlannedAsync(DateTime from, DateTime to) =>
        db.Trips.CountAsync(t =>
            t.PlannedStart >= from &&
            t.PlannedStart < to);

    public async Task<(int OnTime, int Delivered)> CountDeliveriesAsync(
        DateTime since,
        int? driverId = null)
    {
        var query = db.Trips.Where(t =>
            t.DeliveredAt != null &&
            t.DeliveredAt >= since);

        if (driverId is not null)
            query = query.Where(t => t.DriverId == driverId);

        var delivered = await query.CountAsync();

        var onTime = await query.CountAsync(t =>
            t.DeliveredAt <= t.ExpectedArrival);

        return (onTime, delivered);
    }

    public Task<int> CountOpenAlertsAsync() =>
        db.Alerts.CountAsync(a => a.Status == AlertStatus.Open);

    public Task<List<DateTime>> GetDeliveredTimesAsync(DateTime since) =>
        db.Trips
            .Where(t => t.DeliveredAt != null && t.DeliveredAt >= since)
            .Select(t => t.DeliveredAt!.Value)
            .ToListAsync();

    public async Task<List<AlertTypeCountDto>> CountAlertsByTypeAsync(DateTime since)
    {
        var rows = await db.Alerts
            .Where(a => a.CreatedAt >= since)
            .GroupBy(a => a.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows
            .Select(r => new AlertTypeCountDto(r.Type.ToString(), r.Count))
            .ToList();
    }

    public Task<int> CountDriverTripsAsync(int driverId, DateTime from, DateTime to) =>
        db.Trips.CountAsync(t =>
            t.DriverId == driverId &&
            t.PlannedStart >= from &&
            t.PlannedStart < to);

    public Task<int> CountDriverAlertsAsync(int driverId, DateTime since) =>
        db.Alerts.CountAsync(a =>
            a.Trip.DriverId == driverId &&
            a.CreatedAt >= since);
}
