using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;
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

    // FR-22: paged listing with filters, single alert lookup, and status updates.
    Task<PagedResult<AlertResponseDto>> GetPagedAsync(AlertQuery query);
    Task<Alert?> GetByIdAsync(int id);
    Task UpdateAsync(Alert alert);
}