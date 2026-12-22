using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Audit;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

public class AuditLogService(IAuditLogRepository logs) : IAuditLogService
{
    public Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQuery query) =>
        logs.GetPagedAsync(query);
}