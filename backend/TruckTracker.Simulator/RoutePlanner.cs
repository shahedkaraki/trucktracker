
using System.Text.Json;

namespace TruckTracker.Simulator;

public record RoutePoint(double Latitude, double Longitude, double SpeedKmh);

public static class RoutePlanner
{

    public static List<RoutePoint> Load(string routeName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Routes",
            $"{routeName}.json");

        if (!File.Exists(path))
        {
            throw new InvalidOperationException(
                $"Route '{routeName}' was not found at {path}.");
        }

        var json = File.ReadAllText(path);

        var route = JsonSerializer.Deserialize<List<RoutePoint>>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        if (route is null || route.Count == 0)
        {
            throw new InvalidOperationException("Route is empty.");
        }

        return route;
    }

    public static List<RoutePoint> Interpolate(
        List<RoutePoint> waypoints,
        int steps)
    {
        if (steps <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(steps),
                "Steps must be greater than zero.");
        }

        var points = new List<RoutePoint>();

        for (var i = 0; i < waypoints.Count - 1; i++)
        {
            var a = waypoints[i];
            var b = waypoints[i + 1];

            for (var s = 0; s < steps; s++)
            {
                var f = (double)s / steps;

                points.Add(new RoutePoint(
                    a.Latitude + (b.Latitude - a.Latitude) * f,
                    a.Longitude + (b.Longitude - a.Longitude) * f,
                    a.SpeedKmh));
            }
        }

        if (waypoints.Count > 0)
        {
            points.Add(waypoints[^1]);
        }

        return points;
    }
}
