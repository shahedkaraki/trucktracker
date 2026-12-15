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

/// <summary>
/// Represents the number of trips completed on a specific day.
/// </summary>
/// <param name="Day">The date the trips were completed.</param>
/// <param name="Count">The number of trips completed on that day.</param>
public record DailyCountDto(DateOnly Day, int Count);

/// <summary>
/// Represents the number of alerts grouped by alert type.
/// </summary>
/// <param name="Type">The type of alert.</param>
/// <param name="Count">The number of alerts of this type.</param>
public record AlertTypeCountDto(string Type, int Count);

/// <summary>
/// Represents the dashboard statistics for an individual driver.
/// </summary>
/// <param name="TripsThisMonth">The number of trips assigned to the driver this month.</param>
/// <param name="OnTimeRatePercent">The percentage of the driver's deliveries completed on time this month.</param>
/// <param name="Alerts">The number of alerts associated with the driver's trips this month.</param>
public record DriverDashboardDto(
    int TripsThisMonth,
    double OnTimeRatePercent,
    int Alerts);