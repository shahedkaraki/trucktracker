
using Microsoft.Extensions.Options;

namespace TruckTracker.Simulator;

public class SimulatorRunner(
    TruckTrackerApiClient api,
    IOptions<SimulatorSettings> options)
{
    private readonly SimulatorSettings _settings = options.Value;


    public async Task RunAsync(CancellationToken ct)
    { 
        var login = await api.LoginAsync(
            _settings.DriverEmail,
            _settings.DriverPassword,
            ct);

        Console.WriteLine(
            $"Logged in as {login.FullName} ({login.Role}). " +
            $"Token valid until {login.ExpiresAt:HH:mm} UTC.");
    }
}
