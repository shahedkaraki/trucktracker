using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.DTOs.Reports;

namespace TruckTracker.Core.Interfaces
{
    public interface IReportService
    {
        byte[] GenerateTripReportExcel(IEnumerable<TripReportRow> rows, string title = "Trip Report");
        byte[] GenerateTripReportPdf(IEnumerable<TripReportRow> rows, string title = "Trip Report");
    }
}
