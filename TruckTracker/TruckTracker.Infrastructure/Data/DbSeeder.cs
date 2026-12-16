using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Constants;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Infrastructure.Services;

namespace TruckTracker.Infrastructure.Data;

public static class DbSeeder
{
    public const string AdminEmail = "admin@trucktrack.local";
    public const string AdminPassword = "Admin@123";
    private const string DemoPassword = "Demo@123";

    public static void Seed(AppDbContext context)
    {
        // Seed roles if they do not exist
        foreach (var roleName in Roles.All)
        {
            if (!context.Roles.Any(r => r.Name == roleName))
            {
                context.Roles.Add(new Role
                {
                    Name = roleName
                });
            }
        }

        context.SaveChanges();

        // Create the admin once if missing, then continue to demo data seeding
        if (!context.Users.Any(u => u.Email == AdminEmail))
        {
            var adminRole = context.Roles.First(r => r.Name == Roles.Admin);

            var admin = new User
            {
                RoleId = adminRole.Id,
                FullName = "System Admin",
                Email = AdminEmail,
                PhoneNumber = "0790000000",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword),
                MustChangePassword = false
            };

            context.Users.Add(admin);
            context.SaveChanges();
        }

        SeedDemoData(context);
    }

    public static async Task SeedAsync(AppDbContext context)
    {
        foreach (var roleName in Roles.All)
        {
            if (!await context.Roles.AnyAsync(r => r.Name == roleName))
            {
                context.Roles.Add(new Role
                {
                    Name = roleName
                });
            }
        }

        await context.SaveChangesAsync();

        // Create the admin once if missing, then continue to demo data seeding
        if (!await context.Users.AnyAsync(u => u.Email == AdminEmail))
        {
            var adminRole = await context.Roles.FirstAsync(r => r.Name == Roles.Admin);

            var admin = new User
            {
                RoleId = adminRole.Id,
                FullName = "System Admin",
                Email = AdminEmail,
                PhoneNumber = "0790000000",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(AdminPassword),
                MustChangePassword = false
            };

            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }

        SeedDemoData(context);
    }

    private static void SeedDemoData(DbContext db)
    {
        // Ensure demo seeding runs only once so repeated runs stay idempotent
        if (db.Set<Trip>().Any())
            return;

        // Fixed seed so demo records stay deterministic across environments
        var rnd = new Random(42);
        var roleIds = db.Set<Role>().ToDictionary(r => r.Name, r => r.Id);
        var hash = BCrypt.Net.BCrypt.HashPassword(DemoPassword);

        User NewUser(string name, string email, string role, string? licence = null) => new()
        {
            RoleId = roleIds[role],
            FullName = name,
            Email = email,
            PasswordHash = hash,
            PhoneNumber = "079" + rnd.Next(1000000, 9999999),
            MustChangePassword = false,
            LicenceNumber = licence,
            LicenceExpiry = licence is null ? null : DateOnly.FromDateTime(DateTime.UtcNow.AddYears(2))
        };

        var dispatchers = new List<User>
        {
            NewUser("Sara Haddad", "sara.dispatcher@trucktrack.local", Roles.Dispatcher),
            NewUser("Omar Khalil", "omar.dispatcher@trucktrack.local", Roles.Dispatcher)
        };

        var driverNames = new[]
        {
            "Ahmad Ali",
            "Yazan Saleh",
            "Khaled Nasser",
            "Mahmoud Odeh",
            "Fadi Shami",
            "Rami Zoubi"
        };

        var drivers = driverNames
            .Select((n, i) => NewUser(
                n,
                $"{n.Split(' ')[0].ToLowerInvariant()}.driver@trucktrack.local",
                Roles.Driver,
                $"DL-{100200 + i}"))
            .ToList();

        db.Set<User>().AddRange(dispatchers.Concat(drivers));

        var trucks = Enumerable.Range(1, 6).Select(i => new Truck
        {
            PlateNumber = $"JO-100{i}",
            Model = i % 2 == 0 ? "Volvo FH" : "Mercedes Actros",
            CapacityTons = 10 + i * 2,
            Status = i == 5 ? TruckStatus.Maintenance : TruckStatus.Available
        }).ToList();

        db.Set<Truck>().AddRange(trucks);

        Customer NewCustomer(string name, string email) => new()
        {
            Name = name,
            Phone = "06" + rnd.Next(5000000, 5999999),
            Email = email
        };

        var noor = NewCustomer("Al-Noor Foods", "orders@alnoor.test");
        var petra = NewCustomer("Petra Pharma", "logistics@petra.test");
        var build = NewCustomer("Jordan Build Co.", "site@jbuild.test");
        var water = NewCustomer("Desert Water", "supply@dwater.test");

        db.Set<Customer>().AddRange(noor, petra, build, water);

        Zone NewZone(string name, ZoneType type, double lat, double lon, double radiusMeters, Customer? customer = null) => new()
        {
            Name = name,
            Type = type,
            Latitude = lat,
            Longitude = lon,
            RadiusMeters = radiusMeters,
            Customer = customer
        };

        var warehouse = NewZone("Main Warehouse", ZoneType.Warehouse, 31.9454, 35.9284, 300);

        var zones = new List<Zone>
        {
            warehouse,
            NewZone("Zarqa Depot", ZoneType.Warehouse, 32.0728, 36.0880, 300),
            NewZone("Military Area", ZoneType.Restricted, 31.9800, 35.8800, 400),
            NewZone("Airport Perimeter", ZoneType.Restricted, 31.7226, 35.9932, 1500),
            NewZone("Al-Noor Sweifieh", ZoneType.Delivery, 31.9566, 35.8636, 200, noor),
            NewZone("Al-Noor Khalda", ZoneType.Delivery, 31.9946, 35.8381, 200, noor),
            NewZone("Petra Pharma Tlaa Al-Ali", ZoneType.Delivery, 32.0047, 35.8697, 200, petra),
            NewZone("Jordan Build Marka", ZoneType.Delivery, 31.9852, 35.9853, 250, build),
            NewZone("Jordan Build Sahab", ZoneType.Delivery, 31.8710, 36.0050, 250, build),
            NewZone("Desert Water Madaba", ZoneType.Delivery, 31.7167, 35.7939, 250, water)
        };

        db.Set<Zone>().AddRange(zones);
        db.SaveChanges();

        SeedTrips(db, rnd, drivers, trucks, [noor, petra, build, water], zones, warehouse, dispatchers[0]);
    }

    private static void SeedTrips(
        DbContext db,
        Random rnd,
        List<User> drivers,
        List<Truck> trucks,
        List<Customer> customers,
        List<Zone> zones,
        Zone warehouse,
        User defaultDispatcher)
    {
        var plan = Enumerable.Repeat(TripStatus.Completed, 30)
            .Concat(Enumerable.Repeat(TripStatus.Delivered, 5))
            .Concat(Enumerable.Repeat(TripStatus.InTransit, 3))
            .Concat(Enumerable.Repeat(TripStatus.Dispatched, 2))
            .Concat(Enumerable.Repeat(TripStatus.Planned, 7))
            .Concat(Enumerable.Repeat(TripStatus.Cancelled, 5))
            .ToList();

        var freeTrucks = trucks.Where(t => t.Status == TruckStatus.Available).ToList();
        var now = DateTime.UtcNow;
        var active = 0;

        for (var i = 0; i < plan.Count; i++)
        {
            var status = plan[i];
            var customer = customers[i % customers.Count];

            // Assign distinct trucks and drivers to active trips so schedules never collide
            var isActive = status is TripStatus.InTransit or TripStatus.Dispatched;
            var truck = isActive ? freeTrucks[active] : freeTrucks[i % freeTrucks.Count];
            var driver = isActive ? drivers[active] : drivers[i % drivers.Count];

            if (isActive)
                active++;

            var start = status switch
            {
                TripStatus.InTransit => now.AddHours(-1),
                TripStatus.Dispatched => now.AddHours(2),
                TripStatus.Planned => now.AddDays(rnd.Next(0, 4)).AddHours(rnd.Next(1, 8)),
                _ => now.AddDays(-rnd.Next(1, 30)).AddHours(-rnd.Next(0, 10))
            };

            var trip = new Trip
            {
                Reference = $"TRK-{2000 + i}",
                Customer = customer,
                CustomerName = customer.Name,
                CustomerPhone = customer.Phone,
                CustomerEmail = customer.Email,
                PlannedStart = start,
                ExpectedArrival = start.AddHours(4),
                Status = status,
                TrackingToken = TrackingTokens.New(),
                Truck = status == TripStatus.Planned && i % 2 == 0 ? null : truck,
                Driver = status == TripStatus.Planned && i % 2 == 0 ? null : driver,
                CancelReason = status == TripStatus.Cancelled ? "The customer postponed the order." : null
            };

            if (isActive && status == TripStatus.InTransit)
                truck.Status = TruckStatus.OnTrip;

            var deliveries = zones.Where(z => z.Customer == customer).ToList();
            trip.Stops.Add(new TripStop { Zone = warehouse, Sequence = 1 });

            for (var s = 0; s < deliveries.Count; s++)
            {
                trip.Stops.Add(new TripStop
                {
                    Zone = deliveries[s],
                    Sequence = s + 2
                });
            }

            var started = status is TripStatus.InTransit or TripStatus.Delivered or TripStatus.Completed;
            if (started)
                trip.StartedAt = start.AddMinutes(rnd.Next(0, 30));

            if (status is TripStatus.Delivered or TripStatus.Completed)
            {
                trip.DeliveredAt = trip.StartedAt!.Value.AddHours(rnd.NextDouble() < 0.87 ? 3.5 : 4.5);

                foreach (var stop in trip.Stops)
                {
                    stop.ArrivedAt = trip.DeliveredAt.Value.AddMinutes(-30 * (trip.Stops.Count - stop.Sequence));

                    if (stop.Zone.Type == ZoneType.Delivery)
                    {
                        stop.ReceiverName = "Store manager";
                        stop.PodPhotoUrl = null;
                    }
                }
            }

            if (status == TripStatus.Completed)
                trip.CompletedAt = trip.DeliveredAt!.Value.AddHours(1);

            db.Set<Trip>().Add(trip);

            if (started)
                AddPingsAndAlerts(db, rnd, trip, warehouse, deliveries[0], defaultDispatcher, i);
        }

        db.SaveChanges();
    }

    private static void AddPingsAndAlerts(
        DbContext db,
        Random rnd,
        Trip trip,
        Zone from,
        Zone to,
        User dispatcher,
        int index)
    {
        var isInTransit = trip.Status == TripStatus.InTransit;
        var end = trip.DeliveredAt ?? DateTime.UtcNow;
        var maxProgress = isInTransit ? 0.75 : 1.0;
        const int count = 20;

        for (var p = 0; p < count; p++)
        {
            var f = (p / (double)(count - 1)) * maxProgress;
            var speed = p == 8 && index % 3 == 0 ? 104 : rnd.Next(40, 86);

            db.Set<LocationPing>().Add(new LocationPing
            {
                Trip = trip,
                Latitude = from.Latitude + (to.Latitude - from.Latitude) * f,
                Longitude = from.Longitude + (to.Longitude - from.Longitude) * f,
                SpeedKmh = speed,
                RecordedAt = trip.StartedAt!.Value + (end - trip.StartedAt.Value) * f
            });
        }

        var finished = !isInTransit;

        if (index % 3 == 0)
        {
            db.Set<Alert>().Add(NewAlert(
                trip,
                AlertType.Speeding,
                "Speed 104 km/h is above the 90 km/h limit.",
                31.96,
                35.93,
                finished,
                dispatcher));
        }

        if (index % 8 == 0)
        {
            db.Set<Alert>().Add(NewAlert(
                trip,
                AlertType.RestrictedZone,
                "The truck entered the Restricted zone 'Military Area'.",
                31.98,
                35.88,
                finished,
                dispatcher));
        }
    }

    private static Alert NewAlert(
        Trip trip,
        AlertType type,
        string message,
        double lat,
        double lon,
        bool finished,
        User dispatcher) => new()
        {
            Trip = trip,
            Type = type,
            Message = message,
            Latitude = lat,
            Longitude = lon,
            CreatedAt = trip.StartedAt!.Value.AddHours(1),
            Status = finished ? AlertStatus.Resolved : AlertStatus.Open,
            HandledBy = finished ? dispatcher : null,
            HandledAt = finished ? trip.StartedAt.Value.AddHours(1.2) : null,
            ResolutionNote = finished ? "Called the driver, he slowed down." : null
        };
}