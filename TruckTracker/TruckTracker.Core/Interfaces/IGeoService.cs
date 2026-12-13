using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface IGeoService
{
    // Returns the great-circle distance in meters between two coordinates.
    double DistanceMeters(double lat1, double lon1, double lat2, double lon2);

    // Checks whether a coordinate lies within the given zone radius.
    bool IsInside(double latitude, double longitude, Zone zone);
}