using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;


/// <summary>
/// Provides database queries for retrieving admin and dispatcher dashboard statistics.
/// </summary>
public class DashboardRepository(AppDbContext db) : IDashboardRepository
{
    /// <inheritdoc />
    public Task<int> CountTrucksOnTheRoadAsync() =>
        db.Trips
            .Where(t => t.Status == TripStatus.InTransit && t.TruckId != null)
            .Select(t => t.TruckId)
            .Distinct()
            .CountAsync();

    /// <inheritdoc />
    public Task<int> CountTripsPlannedAsync(DateTime from, DateTime to) =>
        db.Trips.CountAsync(t =>
            t.PlannedStart >= from &&
            t.PlannedStart < to);

    /// <inheritdoc />
    public async Task<(int OnTime, int Delivered)> CountDeliveriesAsync(DateTime since)
    {
        var query = db.Trips.Where(t =>
            t.DeliveredAt != null &&
            t.DeliveredAt >= since);

        var delivered = await query.CountAsync();

        var onTime = await query.CountAsync(t =>
            t.DeliveredAt <= t.ExpectedArrival);

        return (onTime, delivered);
    }

    /// <inheritdoc />
    public Task<int> CountOpenAlertsAsync() =>
        db.Alerts.CountAsync(a => a.Status == AlertStatus.Open);
}
