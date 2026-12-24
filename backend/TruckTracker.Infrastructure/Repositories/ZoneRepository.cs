using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Zones;

namespace TruckTracker.Infrastructure.Repositories;

public class ZoneRepository(AppDbContext db) : IZoneRepository
{
    public async Task<PagedResult<ZoneResponseDto>> GetPagedAsync(ZoneQuery q)
    {
        var query = db.Zones.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var search = q.Search.Trim().ToUpper();
            query = query.Where(z => z.Name.ToUpper().Contains(search));
        }

        if (q.Type is not null)
            query = query.Where(z => z.Type == q.Type);

        if (q.CustomerId is not null)
            query = query.Where(z => z.CustomerId == q.CustomerId);

        query = q.Desc
            ? query.OrderByDescending(z => z.Name).ThenBy(z => z.Id)
            : query.OrderBy(z => z.Name).ThenBy(z => z.Id);

        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(z => new ZoneResponseDto(
                z.Id,
                z.CustomerId,
                z.Customer != null ? z.Customer.Name : null,
                z.Name,
                z.Type,
                z.Latitude,
                z.Longitude,
                z.RadiusMeters))
            .ToListAsync();

        return new PagedResult<ZoneResponseDto>(items, page, size, total);
    }

    public Task<List<Zone>> GetForCustomerAsync(int customerId) =>
        db.Zones
            .AsNoTracking()
            .Include(z => z.Customer)
            .Where(z => z.CustomerId == customerId)
            .OrderBy(z => z.Name)
            .ToListAsync();

    public Task<Zone?> GetByIdAsync(int id) =>
        db.Zones
            .Include(z => z.Customer)
            .FirstOrDefaultAsync(z => z.Id == id);

    public Task<bool> CustomerExistsAsync(int customerId) =>
        db.Customers.AnyAsync(c => c.Id == customerId);

    public async Task<Zone> CreateAsync(Zone zone)
    {
        db.Zones.Add(zone);
        await db.SaveChangesAsync();

        return zone;
    }

    public async Task UpdateAsync(Zone zone)
    {
        db.Zones.Update(zone);
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var zone = await db.Zones.FindAsync(id);

        if (zone is null)
            return false;

        db.Zones.Remove(zone);
        await db.SaveChangesAsync();

        return true;
    }

    public Task<bool> IsUsedInTripsAsync(int zoneId) =>
        db.TripStops.AnyAsync(s => s.ZoneId == zoneId);
}
