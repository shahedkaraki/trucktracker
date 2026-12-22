# GPS Simulator (FR-16)

Plays the truck's GPS tracker: logs in as a driver, starts the trip, and sends a GPS ping every 2 seconds.

## Before You Run It

1. The API is running. Check its HTTPS address in `backend/TruckTracker.API/Properties/launchSettings.json`.
2. A trip is **Dispatched** and assigned to the driver configured in `Simulator:DriverEmail`.
3. Run `dotnet dev-certs https --trust` once on this computer.

## Run

**Visual Studio:** Right-click `TruckTracker.Simulator` → Debug → Start New Instance.

**Command line:** From the `backend` folder:

```bash
cd TruckTracker.Simulator
dotnet run -- --Simulator:TripId 39 --Simulator:DriverEmail mahmoud.driver@trucktrack.local --Simulator:Route speeding
```

In a freshly seeded database trip `39` is Dispatched to Mahmoud. On another database, use a Dispatched trip and its driver.

## Routes

| Route        | What happens                                               |
|--------------|------------------------------------------------------------|
| `short`      | Main Warehouse → Al-Noor Sweifieh, normal speed            |
| `speeding`   | Same way, one part at 105 km/h → one Speeding alert        |
| `restricted` | Through the Military Area → one Restricted Zone alert      |

Stop the simulator with `Ctrl+C`.

Every setting can be changed using `--Simulator:<Name> <value>`.