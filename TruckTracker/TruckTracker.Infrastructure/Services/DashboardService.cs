using TruckTracker.Core.DTOs.Dashboard;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

/// <summary>
/// Handles business logic for calculating admin and dispatcher dashboard statistics.
/// </summary>
public class DashboardService(IDashboardRepository data) : IDashboardService
{

    /// <inheritdoc />
    public async Task<KpiDto> GetKpisAsync()
    {
        var now = DateTime.UtcNow;
        var today = now.Date;

        var (onTime, delivered) =
            await data.CountDeliveriesAsync(now.AddDays(-30));

        return new KpiDto(
            await data.CountTrucksOnTheRoadAsync(),
            await data.CountTripsPlannedAsync(today, today.AddDays(1)),
            CalculateOnTimeRate(onTime, delivered),
            await data.CountOpenAlertsAsync());
    }

    /// <summary>
    /// Calculates the percentage of deliveries completed on time.
    /// </summary>
    /// <param name="onTime">The number of on-time deliveries.</param>
    /// <param name="delivered">The total number of deliveries.</param>
    /// <returns>The on-time delivery rate as a percentage, rounded to one decimal place.</returns>
    private static double CalculateOnTimeRate(int onTime, int delivered) =>
        delivered == 0 ? 0 : Math.Round(100.0 * onTime / delivered, 1);

    /// <inheritdoc />
    public async Task<List<DailyCountDto>> GetTripsCompletedPerDayAsync()
    {
        var firstDay = DateTime.UtcNow.Date.AddDays(-13);
        var deliveryTimes = await data.GetDeliveredTimesAsync(firstDay);

        return Enumerable.Range(0, 14)
            .Select(i => firstDay.AddDays(i))
            .Select(day => new DailyCountDto(
                DateOnly.FromDateTime(day),
                deliveryTimes.Count(t => t.Date == day)))
            .ToList();
    }

    /// <inheritdoc />
    public Task<List<AlertTypeCountDto>> GetAlertsByTypeAsync() =>
        data.CountAlertsByTypeAsync(DateTime.UtcNow.AddDays(-30));

    /// <inheritdoc />
    public async Task<DriverDashboardDto> GetDriverAsync(int driverId)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(
            now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var nextMonthStart = monthStart.AddMonths(1);

        var (onTime, delivered) =
            await data.CountDeliveriesAsync(monthStart, driverId);

        return new DriverDashboardDto(
            await data.CountDriverTripsAsync(driverId, monthStart, nextMonthStart),
            CalculateOnTimeRate(onTime, delivered),
            await data.CountDriverAlertsAsync(driverId, monthStart));
    }

}
