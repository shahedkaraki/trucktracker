using System.Threading.Tasks;
using TruckTracker.Core.DTOs.Dashboard;

namespace TruckTracker.Core.Repositories;

public interface IDashboardRepository
{
    Task<int> CountTrucksOnTheRoadAsync();

    Task<int> CountTripsPlannedAsync(DateTime from, DateTime to);

    Task<(int OnTime, int Delivered)> CountDeliveriesAsync(
        DateTime since,
        int? driverId = null);

    Task<int> CountOpenAlertsAsync();

    Task<List<DateTime>> GetDeliveredTimesAsync(DateTime since);

    Task<List<AlertTypeCountDto>> CountAlertsByTypeAsync(DateTime since);

    Task<int> CountDriverTripsAsync(int driverId, DateTime from, DateTime to);

    Task<int> CountDriverAlertsAsync(int driverId, DateTime since);
}