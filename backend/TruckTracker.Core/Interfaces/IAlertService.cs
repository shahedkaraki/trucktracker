using System;
using System.Threading.Tasks;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;

namespace TruckTracker.Core.Interfaces;

public interface IAlertService
{
    Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt);

    Task<PagedResult<AlertResponseDto>> GetPagedAsync(AlertQuery query);
    Task AcknowledgeAsync(int id, int userId);
    Task ResolveAsync(int id, int userId, ResolveAlertDto dto);
}