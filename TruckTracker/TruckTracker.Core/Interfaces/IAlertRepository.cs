using System.Collections.Generic;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Interfaces;

public interface IAlertRepository
{
    // Checks whether an Open alert of the given type already exists for the trip since the cutoff timestamp.
    Task<bool> HasRecentOpenAsync(int tripId, AlertType type, DateTime since);

    // Persists a newly created alert entity.
    Task<Alert> CreateAsync(Alert alert);

    // Returns all restricted zones used for geofence evaluation.
    Task<List<Zone>> GetRestrictedZonesAsync();
}