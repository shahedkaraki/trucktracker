namespace TruckTracker.Core.DTOs.Dashboard;

/// <summary>
/// Represents the key performance indicators displayed on the admin and dispatcher dashboard.
/// </summary>
/// <param name="TrucksOnTheRoad">The number of distinct trucks currently assigned to in-transit trips.</param>
/// <param name="TripsToday">The number of trips planned to start today.</param>
/// <param name="OnTimeRatePercent">The percentage of trips delivered on time during the last 30 days.</param>
/// <param name="OpenAlerts">The total number of alerts currently in the Open status.</param>
public record KpiDto(
    int TrucksOnTheRoad,
    int TripsToday,
    double OnTimeRatePercent,
    int OpenAlerts);

