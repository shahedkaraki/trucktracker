using TruckTracker.Core.DTOs.Reports;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Data access contract for querying trips, alert counts, and route pings for reports.
/// </summary>
public interface IReportRepository
{
    /// <summary>
    /// Retrieves trips whose planned start falls within [from, to) ordered chronologically.
    /// </summary>
    Task<List<ReportTripData>> GetTripsAsync(DateTime from, DateTime to);

    /// <summary>
    /// Retrieves ordered location pings for the specified trip IDs.
    /// </summary>
    Task<List<ReportPoint>> GetPointsAsync(List<int> tripIds);
}