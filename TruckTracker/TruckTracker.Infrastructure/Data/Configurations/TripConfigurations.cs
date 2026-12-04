using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations;

// Fluent API configuration (Lecture 4): the database rules live here in Infrastructure,
// never on the entity classes in Core. AppDbContext calls ApplyConfigurationsFromAssembly,
// so these classes are found automatically; nobody needs to register them.

/// <summary>Database rules for the Trips table (FR-10 to FR-14).</summary>
public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        // The dispatcher's reference ("TRK-1001"): required, max 30 characters, and unique.
        // The service checks it first (409), the unique index is the second line of defence.
        builder.Property(t => t.Reference).IsRequired().HasMaxLength(30);
        builder.HasIndex(t => t.Reference).IsUnique();

        // Customer contact details copied onto the trip when it is created (FR-10).
        // The lengths MATCH the Customers table (Name 200, Phone 20, Email 200): the service
        // copies these values from the customer, so a shorter column here would make the
        // INSERT fail for a customer with a long name. The CreateTripRequestValidator
        // limits what a dispatcher may type for one trip, which is shorter and still fits.
        builder.Property(t => t.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(t => t.CustomerPhone).IsRequired().HasMaxLength(20);
        builder.Property(t => t.CustomerEmail).IsRequired().HasMaxLength(200);

        // Store the enum as text ('Planned', 'Dispatched', ...) instead of a number,
        // so rows are readable in pgAdmin and the Appendix B test SQL works.
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

        // Public tracking token (FR-23): random and unique, never the trip Id (brief section 4).
        // 64 is enough for the 43-character URL-safe token the service generates.
        builder.Property(t => t.TrackingToken).IsRequired().HasMaxLength(64);
        builder.HasIndex(t => t.TrackingToken).IsUnique();

        // Reason is optional; it is only filled when a trip is cancelled.
        builder.Property(t => t.CancelReason).HasMaxLength(500);

        // Relationships. Restrict = the database refuses to delete a customer, truck or
        // driver that still has trips, so history is never lost by accident.
        builder.HasOne(t => t.Customer).WithMany()
               .HasForeignKey(t => t.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);

        // Truck and driver are optional (null until FR-11 assigns them).
        builder.HasOne(t => t.Truck).WithMany()
               .HasForeignKey(t => t.TruckId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Driver).WithMany()
               .HasForeignKey(t => t.DriverId)
               .OnDelete(DeleteBehavior.Restrict);

        // Indexes for the queries we know are coming.
        builder.HasIndex(t => t.Status);        // list filters (FR-13), "trucks on the road" (FR-25)
        builder.HasIndex(t => t.PlannedStart);  // date range filter and "trips today"
    }
}

/// <summary>Database rules for the TripStops table: the Trip-Zone join table.</summary>
public class TripStopConfiguration : IEntityTypeConfiguration<TripStop>
{
    public void Configure(EntityTypeBuilder<TripStop> builder)
    {
        // Proof of delivery fields (FR-20), both optional.
        builder.Property(s => s.ReceiverName).HasMaxLength(100);
        builder.Property(s => s.PodPhotoUrl).HasMaxLength(300);

        // Cascade: deleting a trip deletes its stops (they mean nothing alone).
        builder.HasOne(s => s.Trip).WithMany(t => t.Stops)
               .HasForeignKey(s => s.TripId)
               .OnDelete(DeleteBehavior.Cascade);

        // Restrict: a zone that is used as a stop cannot be deleted.
        builder.HasOne(s => s.Zone).WithMany()
               .HasForeignKey(s => s.ZoneId)
               .OnDelete(DeleteBehavior.Restrict);

        // One stop per position in a trip: a composite unique index, like
        // (StudentId, CourseId) on Enrollment in Lecture 4.
        builder.HasIndex(s => new { s.TripId, s.Sequence }).IsUnique();
    }
}
