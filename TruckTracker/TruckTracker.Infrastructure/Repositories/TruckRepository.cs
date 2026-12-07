using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;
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

