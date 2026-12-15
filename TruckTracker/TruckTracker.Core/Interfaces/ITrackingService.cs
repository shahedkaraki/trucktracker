using TruckTracker.Core.DTOs.Tracking;

namespace TruckTracker.Core.Interfaces;

public interface ITrackingService
{
    // Resolves public tracking details by token and enforces link expiration rules (FR-23).
    Task<PublicTrackingDto> GetAsync(string token);
}