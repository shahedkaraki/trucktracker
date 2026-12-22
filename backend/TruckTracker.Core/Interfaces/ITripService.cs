using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;

namespace TruckTracker.Core.Interfaces;

public interface ITripService
{
    Task<TripResponseDto> AssignAsync(int tripId, AssignTripRequest request);

    Task<TripResponseDto> DispatchAsync(int tripId);

    Task<TripResponseDto> CloseAsync(int tripId);

    Task<TripResponseDto> CancelAsync(int tripId, CancelTripRequest request);

    Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery query);

    Task<TripDetailsDto> GetDetailsAsync(int id);

    Task<TripResponseDto> CreateAsync(CreateTripRequest request);

    Task<TripResponseDto> GetByIdAsync(int id);
}
