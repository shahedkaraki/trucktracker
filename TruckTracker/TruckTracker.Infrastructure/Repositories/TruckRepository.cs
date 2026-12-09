using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;


namespace TruckTracker.Infrastructure.Repositories;

/// <summary>
/// Provides database operations for managing trucks.
/// Implements the ITruckRepository contract using Entity Framework Core.
/// </summary>
public class TruckRepository(AppDbContext db) : ITruckRepository
    {

    /// <summary>
    /// Retrieves all trucks ordered by their plate numbers.
    /// </summary>
    public Task<List<Truck>> GetAllAsync() =>
        db.Trucks
            .AsNoTracking()
            .OrderBy(t => t.PlateNumber)
            .ToListAsync();


    /// <summary>
    /// Retrieves trucks with optional search and status filtering,
    /// sorting, and pagination.
    /// </summary>
    public async Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery q)
    {
        var query = db.Trucks.AsNoTracking().AsQueryable();

        // Search by plate number or model.
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var search = q.Search.Trim().ToUpper();

            query = query.Where(t =>
                t.PlateNumber.ToUpper().Contains(search) ||
                t.Model.ToUpper().Contains(search));
        }

        // Filter by truck status.
        if (q.Status is not null)
            query = query.Where(t => t.Status == q.Status);

        // Sort by the requested field.
        query = (q.SortBy.ToLower(), q.Desc) switch
        {
            ("model", false) => query.OrderBy(t => t.Model).ThenBy(t => t.Id),
            ("model", true) => query.OrderByDescending(t => t.Model).ThenBy(t => t.Id),

            ("capacity", false) => query.OrderBy(t => t.CapacityTons).ThenBy(t => t.Id),
            ("capacity", true) => query.OrderByDescending(t => t.CapacityTons).ThenBy(t => t.Id),

            (_, true) => query.OrderByDescending(t => t.PlateNumber).ThenBy(t => t.Id),

            _ => query.OrderBy(t => t.PlateNumber).ThenBy(t => t.Id)
        };

        // Validate pagination values.
        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        // Count matching records before pagination.
        var total = await query.CountAsync();

        // Retrieve only the requested page.
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(t => new TruckResponseDto(
                t.Id,
                t.PlateNumber,
                t.Model,
                t.CapacityTons,
                t.Status,
                t.PhotoUrl))
            .ToListAsync();

        return new PagedResult<TruckResponseDto>(items, page, size, total);
    }




    public async Task<Truck?> GetByIdAsync(int id) =>
        await db.Trucks.FindAsync(id);

    
    public async Task<Truck> CreateAsync(Truck truck)
    {
        db.Trucks.Add(truck);
        await db.SaveChangesAsync();

        return truck;
    }

   
    public async Task UpdateAsync(Truck truck)
    {
        db.Trucks.Update(truck);
        await db.SaveChangesAsync();
    }

    
    public async Task<bool> DeleteAsync(int id)
    {
        var truck = await db.Trucks.FindAsync(id);

        if (truck is null)
            return false;

        db.Trucks.Remove(truck);
        await db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Checks whether a plate number is already assigned to another truck.
    /// Optionally excludes a truck during update operations.
    /// </summary>
    public Task<bool> PlateExistsAsync(string plate, int? exceptId = null) =>
        db.Trucks.AnyAsync(t =>
            t.PlateNumber == plate && t.Id != exceptId);

    /// <summary>
    /// Checks whether a truck is associated with any trips.
    /// </summary>
    public Task<bool> HasTripsAsync(int truckId) =>
        db.Trips.AnyAsync(t => t.TruckId == truckId);






    }

