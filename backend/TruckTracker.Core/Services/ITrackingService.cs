using TruckTracker.Core.DTOs.Tracking;

namespace TruckTracker.Core.Services;

public interface ITrackingService
{
    Task<PublicTrackingDto> GetAsync(string token);
}