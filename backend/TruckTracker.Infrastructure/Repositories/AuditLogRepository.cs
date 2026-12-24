using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Audit;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class AuditLogRepository(AppDbContext db) : IAuditLogRepository
{
    public async Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQuery q)
    {
        var query = db.AuditLogs.AsNoTracking().AsQueryable();

        if (q.UserId is not null)
            query = query.Where(a => a.UserId == q.UserId);

        if (!string.IsNullOrWhiteSpace(q.Action))
            query = query.Where(a => a.Action == q.Action.Trim());

        if (q.From is not null)
            query = query.Where(a => a.Timestamp >= q.From.Value.ToUniversalTime());

        if (q.To is not null)
            query = query.Where(a => a.Timestamp < q.To.Value.ToUniversalTime());

        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.Timestamp)
            .ThenByDescending(a => a.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(a => new AuditLogDto(
                a.Id,
                a.UserId,
                a.User != null ? a.User.FullName : null,
                a.Action,
                a.EntityName,
                a.EntityId,
                a.Details,
                a.Timestamp))
            .ToListAsync();

        return new PagedResult<AuditLogDto>(items, page, size, total);
    }
}