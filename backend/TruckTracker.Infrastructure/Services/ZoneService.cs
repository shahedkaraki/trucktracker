using FluentValidation;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;
using TruckTracker.Core.Mappings;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Infrastructure.Services;

public class ZoneService(
    IZoneRepository zones,
    IValidator<CreateZoneDto> createValidator,
    IValidator<CreateDeliveryZoneDto> createDeliveryValidator,
    IValidator<UpdateZoneDto> updateValidator) : IZoneService
{
    public Task<PagedResult<ZoneResponseDto>> GetPagedAsync(ZoneQuery query) =>
        zones.GetPagedAsync(query);

    public async Task<List<ZoneResponseDto>> GetForCustomerAsync(int customerId)
    {
        if (!await zones.CustomerExistsAsync(customerId))
            throw new NotFoundException($"Customer {customerId} was not found.");

        return (await zones.GetForCustomerAsync(customerId))
            .Select(z => z.ToDto())
            .ToList();
    }

    public async Task<ZoneResponseDto> GetByIdAsync(int id) =>
        (await zones.GetByIdAsync(id)
            ?? throw new NotFoundException($"Zone {id} was not found."))
            .ToDto();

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
