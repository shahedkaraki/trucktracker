using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface IGeoService
{
    double DistanceMeters(double lat1, double lon1, double lat2, double lon2);
    bool IsInside(double latitude, double longitude, Zone zone);
}
