using TruckTracker.Core.DTOs.Reports;

namespace TruckTracker.Core.Interfaces;

public interface IReportService
{
    byte[] BuildTripsExcel(IReadOnlyList<TripReportRow> rows);
    byte[] BuildTripsPdf(IReadOnlyList<TripReportRow> rows, DateTime from, DateTime to);
}
