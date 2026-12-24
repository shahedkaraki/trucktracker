using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Repositories;

public interface IAlertRepository
{
    Task<bool> HasRecentOpenAsync(int tripId, AlertType type, DateTime since);

    Task<Alert> CreateAsync(Alert alert);

    Task<List<Zone>> GetRestrictedZonesAsync();

    Task<PagedResult<AlertResponseDto>> GetPagedAsync(AlertQuery query);
    Task<Alert?> GetByIdAsync(int id);
    Task UpdateAsync(Alert alert);
}