using TruckTracker.Core.DTOs.Dashboard;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Defines business operations for retrieving dashboard KPI data.
/// </summary>
public interface IDashboardService
{
    /// <summary>
    /// Retrieves the key performance indicators for the admin and dispatcher dashboard.
    /// </summary>
    /// <returns>The dashboard KPI data.</returns>
    Task<KpiDto> GetKpisAsync();

    /// <summary>
    /// Retrieves the number of trips completed per day over the last 14 days.
    /// </summary>
    /// <returns>The daily trip completion counts, including days with zero completions.</returns>
    Task<List<DailyCountDto>> GetTripsCompletedPerDayAsync();

    /// <summary>
    /// Retrieves alert counts grouped by type over the last 30 days.
    /// </summary>
    /// <returns>The alert counts grouped by type.</returns>
    Task<List<AlertTypeCountDto>> GetAlertsByTypeAsync();

    /// <summary>
    /// Retrieves dashboard statistics for a specific driver.
    /// </summary>
    /// <param name="driverId">The driver's ID.</param>
    /// <returns>The driver's dashboard statistics.</returns>
    Task<DriverDashboardDto> GetDriverAsync(int driverId);
}

