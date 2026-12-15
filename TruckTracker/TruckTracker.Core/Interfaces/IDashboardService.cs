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
}

