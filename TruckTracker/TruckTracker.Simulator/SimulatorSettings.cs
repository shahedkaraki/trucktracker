
namespace TruckTracker.Simulator;
public class SimulatorSettings
{
    public string ApiBaseUrl { get; set; } = "https://localhost:7001/";

    public string DriverEmail { get; set; } = string.Empty;

    public string DriverPassword { get; set; } = string.Empty;

    public int TripId { get; set; }

    public string Route { get; set; } = "short";

    public int IntervalSeconds { get; set; } = 2;

    public int StepsBetweenPoints { get; set; } = 4;
}
