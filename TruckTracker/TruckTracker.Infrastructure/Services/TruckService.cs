using FluentValidation;
using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Mappings;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.Storage;

namespace TruckTracker.Infrastructure.Services;

/// <summary>
/// Handles truck business logic and coordinates operations between
/// validators and the truck repository.
/// </summary>
public class TruckService(
    ITruckRepository trucks,
    IValidator<CreateTruckDto> createValidator,
    IValidator<UpdateTruckDto> updateValidator,
    IImageService images) : ITruckService
{

    /// <summary>
    /// Retrieves a paginated list of trucks from the repository.
    /// </summary>
    public Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery query) =>
        trucks.GetPagedAsync(query);


    public async Task<TruckResponseDto> GetByIdAsync(int id)
    {
        var truck = await trucks.GetByIdAsync(id)
            ?? throw new NotFoundException($"Truck {id} was not found.");

        return truck.ToDto();
    }

    /// <summary>
    /// Validates and creates a new truck with an Available status.
    /// Checks that the plate number is unique before saving.
    /// </summary>
    public async Task<TruckResponseDto> CreateAsync(CreateTruckDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);

        var plate = dto.PlateNumber.Trim().ToUpperInvariant();

        if (await trucks.PlateExistsAsync(plate))
            throw new ConflictException(
                $"A truck with plate {plate} already exists.");

        var truck = await trucks.CreateAsync(new Truck
        {
            PlateNumber = plate,
            Model = dto.Model.Trim(),
            CapacityTons = dto.CapacityTons,
            Status = TruckStatus.Available
        });

        return truck.ToDto();
    }

    /// <summary>
    /// Validates and updates an existing truck.
    /// Prevents updating trucks that are currently on a trip
    /// and checks for duplicate plate numbers.
    /// </summary>
    public async Task UpdateAsync(int id, UpdateTruckDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);

        var truck = await trucks.GetByIdAsync(id)
            ?? throw new NotFoundException($"Truck {id} was not found.");

        var plate = dto.PlateNumber.Trim().ToUpperInvariant();

        if (await trucks.PlateExistsAsync(plate, id))
            throw new ConflictException(
                $"A truck with plate {plate} already exists.");

        if (truck.Status == TruckStatus.OnTrip)
            throw new BadRequestException(
                "This truck is on a trip. Its status changes when the trip is closed.");

        truck.PlateNumber = plate;
        truck.Model = dto.Model.Trim();
        truck.CapacityTons = dto.CapacityTons;
        truck.Status = dto.Status;

        await trucks.UpdateAsync(truck);
    }


    /// <summary>
    /// Uploads a new photo for an existing truck and replaces its previous photo.
    /// </summary>
    /// <param name="id">The unique identifier of the truck.</param>
    /// <param name="content">The uploaded image content.</param>
    /// <param name="fileName">The original name of the uploaded image.</param>
    /// <param name="length">The size of the uploaded image in bytes.</param>
    /// <returns>The URL of the uploaded truck photo.</returns>
    public async Task<string> UpdatePhotoAsync(
        int id,
        Stream content,
        string fileName,
        long length)
    {
        var truck = await trucks.GetByIdAsync(id)
            ?? throw new NotFoundException($"Truck {id} was not found.");

        var oldPhotoUrl = truck.PhotoUrl;

        var url = await images.SaveImageAsync(
            content,
            fileName,
            length,
            "trucks");

        truck.PhotoUrl = url;

        await trucks.UpdateAsync(truck);

        // remove the old photo
        await images.DeleteImage(oldPhotoUrl);

        return url;
    }


    public async Task DeleteAsync(int id)
    {
        if (await trucks.GetByIdAsync(id) is null)
            throw new NotFoundException($"Truck {id} was not found.");

        if (await trucks.HasTripsAsync(id))
            throw new ConflictException(
                "This truck has trips and cannot be deleted. Set it to Maintenance instead.");

        await trucks.DeleteAsync(id);
    }
}
