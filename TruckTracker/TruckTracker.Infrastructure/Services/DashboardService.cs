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

}
