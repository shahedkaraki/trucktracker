using TruckTracker.Core.DTOs.Reports;

namespace TruckTracker.Core.Repositories;

public interface IReportRepository
{
    Task<List<ReportTripData>> GetTripsAsync(DateTime from, DateTime to);

    Task<List<ReportPoint>> GetPointsAsync(List<int> tripIds);
}