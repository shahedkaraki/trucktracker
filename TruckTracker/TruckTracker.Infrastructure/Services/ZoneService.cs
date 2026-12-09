using FluentValidation;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Mappings;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Infrastructure.Services;

/// <summary>
/// Handles the business logic for managing zones, including standalone zones,
/// customer-specific Delivery zones, and restrictions on deleting zones used by trips.
/// </summary>
public class ZoneService(
    IZoneRepository zones,
    IValidator<CreateZoneDto> createValidator,
    IValidator<CreateDeliveryZoneDto> createDeliveryValidator,
    IValidator<UpdateZoneDto> updateValidator) : IZoneService
{
    /// <summary>
    /// Retrieves all zones and maps them to response DTOs.
    /// </summary>
    public async Task<List<ZoneResponseDto>> GetAllAsync() =>
        (await zones.GetAllAsync())
            .Select(z => z.ToDto())
            .ToList();

    /// <summary>
    /// Retrieves a paginated list of zones from the repository.
    /// </summary>
    public Task<PagedResult<ZoneResponseDto>> GetPagedAsync(ZoneQuery query) =>
        zones.GetPagedAsync(query);

    /// <summary>
    /// Retrieves all zones associated with a specific customer.
    /// Throws an exception if the customer does not exist.
    /// </summary>
    public async Task<List<ZoneResponseDto>> GetForCustomerAsync(int customerId)
    {
        if (!await zones.CustomerExistsAsync(customerId))
            throw new NotFoundException($"Customer {customerId} was not found.");

        return (await zones.GetForCustomerAsync(customerId))
            .Select(z => z.ToDto())
            .ToList();
    }

    /// <summary>
    /// Retrieves a zone by ID and maps it to a response DTO.
    /// Throws an exception if the zone does not exist.
    /// </summary>
    public async Task<ZoneResponseDto> GetByIdAsync(int id) =>
        (await zones.GetByIdAsync(id)
            ?? throw new NotFoundException($"Zone {id} was not found."))
            .ToDto();

    /// <summary>
    /// Validates and creates a standalone Warehouse or Restricted zone.
    /// Delivery zones must be created through a customer's zones endpoint.
    /// </summary>
    public async Task<ZoneResponseDto> CreateAsync(CreateZoneDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);

        var zone = await zones.CreateAsync(new Zone
        {
            Name = dto.Name.Trim(),
            Type = dto.Type,
            CustomerId = null,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            RadiusMeters = dto.RadiusMeters
        });

        return await GetByIdAsync(zone.Id);
    }


    /// <summary>
    /// Validates and creates a Delivery zone associated with an existing customer.
    /// Throws an exception if the specified customer does not exist.
    /// </summary>
    public async Task<ZoneResponseDto> CreateForCustomerAsync(
        int customerId,
        CreateDeliveryZoneDto dto)
    {
        await createDeliveryValidator.ValidateAndThrowAsync(dto);

        if (!await zones.CustomerExistsAsync(customerId))
            throw new NotFoundException($"Customer {customerId} was not found.");

        var zone = await zones.CreateAsync(new Zone
        {
            Name = dto.Name.Trim(),
            Type = ZoneType.Delivery,
            CustomerId = customerId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            RadiusMeters = dto.RadiusMeters
        });

        return await GetByIdAsync(zone.Id);
    }


    /// <summary>
    /// Validates and updates the editable properties of an existing zone.
    /// Preserves the zone type and customer association.
    /// </summary>
    public async Task UpdateAsync(int id, UpdateZoneDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);

        var zone = await zones.GetByIdAsync(id)
            ?? throw new NotFoundException($"Zone {id} was not found.");

        zone.Name = dto.Name.Trim();
        zone.Latitude = dto.Latitude;
        zone.Longitude = dto.Longitude;
        zone.RadiusMeters = dto.RadiusMeters;

        await zones.UpdateAsync(zone);
    }

    /// <summary>
    /// Deletes a zone only if it exists and is not referenced by any trip stop.
    /// Throws a conflict exception when the zone is used by an existing trip.
    /// </summary>
    public async Task DeleteAsync(int id)
    {
        if (await zones.GetByIdAsync(id) is null)
            throw new NotFoundException($"Zone {id} was not found.");

        if (await zones.IsUsedInTripsAsync(id))
            throw new ConflictException(
                "This zone is a stop of a trip and cannot be deleted.");

        await zones.DeleteAsync(id);
    }
}
