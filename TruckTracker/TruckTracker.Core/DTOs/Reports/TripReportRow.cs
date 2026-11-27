using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.DTOs.Reports
{
    public class TripReportRow
    {
        public int TripId { get; set; }
        public string TripCode { get; set; } = string.Empty;
        public string TruckPlate { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
