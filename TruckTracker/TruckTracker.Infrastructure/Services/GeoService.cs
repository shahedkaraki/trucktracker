using System;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

// Calculates great-circle distances and checks geofence containment using Haversine.
public class GeoService : IGeoService
{
    private const double EarthRadiusMeters = 6_371_000;

    public double DistanceMeters(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusMeters * c;
    }

    // Inclusive at the zone radius boundary.
    public bool IsInside(double latitude, double longitude, Zone zone) =>
        DistanceMeters(latitude, longitude, zone.Latitude, zone.Longitude) <= zone.RadiusMeters;

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}