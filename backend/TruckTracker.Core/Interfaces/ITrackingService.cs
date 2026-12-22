using TruckTracker.Core.DTOs.Tracking;

namespace TruckTracker.Core.Interfaces;

public interface ITrackingService
{
    Task<PublicTrackingDto> GetAsync(string token);
}