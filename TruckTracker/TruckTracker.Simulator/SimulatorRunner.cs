
using Microsoft.Extensions.Options;

namespace TruckTracker.Simulator;

public class SimulatorRunner(
    TruckTrackerApiClient api,
    IOptions<SimulatorSettings> options)
{
    private readonly SimulatorSettings _settings = options.Value;

    public async Task RunAsync(CancellationToken ct)
    {
        if (_settings.IntervalSeconds <= 0)
        {
            throw new InvalidOperationException(
                "IntervalSeconds must be greater than zero.");
        }

        var points = RoutePlanner.Interpolate(
            RoutePlanner.Load(_settings.Route),
            _settings.StepsBetweenPoints);

        Console.WriteLine(
            $"Route '{_settings.Route}': {points.Count} pings, " +
            $"one every {_settings.IntervalSeconds} s, trip {_settings.TripId}.");

        var login = await api.LoginAsync(
            _settings.DriverEmail,
            _settings.DriverPassword,
            ct);

        Console.WriteLine($"Logged in as {login.FullName} ({login.Role}).");

        using (var start = await api.StartTripAsync(_settings.TripId, ct))
        {
            if (start.IsSuccessStatusCode)
            {
                Console.WriteLine("Trip started: In Transit.");
            }
            else
            {
                Console.WriteLine(
                    $"Start: {(int)start.StatusCode} " +
                    $"{await start.Content.ReadAsStringAsync(ct)}" +
                    " (continuing: fine if the trip is already In Transit)");
            }
        }

        using var timer = new PeriodicTimer(
            TimeSpan.FromSeconds(_settings.IntervalSeconds));

        var sent = 0;

        try
        {
            while (sent < points.Count && await timer.WaitForNextTickAsync(ct))
            {
                var point = points[sent];

                using var response = await api.SendPingAsync(
                    _settings.TripId,
                    point,
                    ct);

                sent++;

                Console.WriteLine(
                    $"{sent,3}/{points.Count}  " +
                    $"{point.Latitude:F5}, {point.Longitude:F5}  " +
                    $"{point.SpeedKmh,4:0} km/h  -> {(int)response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine(await response.Content.ReadAsStringAsync(ct));

                    Environment.ExitCode = 1;
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Stopped with Ctrl+C.");
        }

        Console.WriteLine($"Done: {sent} pings sent.");
    }
}
