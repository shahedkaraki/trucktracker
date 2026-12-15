using System.Threading.Tasks;

namespace TruckTracker.Core.Interfaces;


/// <summary>
/// Defines database operations for retrieving dashboard KPI data.
/// </summary>
public interface IDashboardRepository
{
    /// <summary>
    /// Counts distinct trucks currently assigned to in-transit trips.
    /// </summary>
    /// <returns>The number of trucks on the road.</returns>
    Task<int> CountTrucksOnTheRoadAsync();

    /// <summary>
    /// Counts trips planned to start within the specified date range.
    /// </summary>
    /// <param name="from">The inclusive start of the date range.</param>
    /// <param name="to">The exclusive end of the date range.</param>
    /// <returns>The number of planned trips.</returns>
    Task<int> CountTripsPlannedAsync(DateTime from, DateTime to);

    /// <summary>
    /// Counts delivered trips and those delivered on or before their expected arrival time.
    /// </summary>
    /// <param name="since">The starting date for the delivery records.</param>
    /// <returns>The number of on-time deliveries and the total number of deliveries.</returns>
    Task<(int OnTime, int Delivered)> CountDeliveriesAsync(DateTime since);

    /// <summary>
    /// Counts alerts that are currently open.
    /// </summary>
    /// <returns>The number of open alerts.</returns>
    Task<int> CountOpenAlertsAsync();
}