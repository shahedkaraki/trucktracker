namespace TruckTracker.Core.DTOs.Dashboard;

public record KpiDto(
    int TrucksOnTheRoad,
    int TripsToday,
    double OnTimeRatePercent,
    int OpenAlerts);

public record DailyCountDto(DateOnly Day, int Count);

public record AlertTypeCountDto(string Type, int Count);

public record DriverDashboardDto(
    int TripsThisMonth,
    double OnTimeRatePercent,
    int Alerts);