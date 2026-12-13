using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Interfaces;

public interface IAlertRepository
{
    Task<bool> HasRecentOpenAsync(int tripId, AlertType type, DateTime since); 
    Task<Alert> CreateAsync(Alert alert);
    Task<List<Zone>> GetRestrictedZonesAsync();
}