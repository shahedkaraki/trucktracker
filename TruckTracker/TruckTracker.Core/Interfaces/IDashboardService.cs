using TruckTracker.Core.DTOs.Dashboard;

namespace TruckTracker.Core.Interfaces;

public interface IDashboardService
{
    Task<KpiDto> GetKpisAsync();

    Task<List<DailyCountDto>> GetTripsCompletedPerDayAsync();

    Task<List<AlertTypeCountDto>> GetAlertsByTypeAsync();

    Task<DriverDashboardDto> GetDriverAsync(int driverId);
}

