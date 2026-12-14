using System;
using System.Threading.Tasks;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;

namespace TruckTracker.Core.Interfaces;

public interface IAlertService
{
    // Called by Aya's ping endpoint for every saved ping (FR-21).
    // Assumes the trip already exists and recordedAt is in UTC.
    Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt);

    // FR-22: paged listing with filters, acknowledging, and resolving alerts.
    Task<PagedResult<AlertResponseDto>> GetPagedAsync(AlertQuery query);
    Task AcknowledgeAsync(int id, int userId);
    Task ResolveAsync(int id, int userId, ResolveAlertDto dto);
}