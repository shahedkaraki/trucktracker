using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations;

public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.Property(t => t.Reference).IsRequired().HasMaxLength(30);
        builder.HasIndex(t => t.Reference).IsUnique();

        builder.Property(t => t.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(t => t.CustomerPhone).IsRequired().HasMaxLength(20);
        builder.Property(t => t.CustomerEmail).IsRequired().HasMaxLength(200);

        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

        builder.Property(t => t.TrackingToken).IsRequired().HasMaxLength(64);
        builder.HasIndex(t => t.TrackingToken).IsUnique();

        builder.Property(t => t.CancelReason).HasMaxLength(500);

        builder.HasOne(t => t.Customer).WithMany()
               .HasForeignKey(t => t.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Truck).WithMany()
               .HasForeignKey(t => t.TruckId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Driver).WithMany()
               .HasForeignKey(t => t.DriverId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.PlannedStart);
    }
}

public class TripStopConfiguration : IEntityTypeConfiguration<TripStop>
{
    public void Configure(EntityTypeBuilder<TripStop> builder)
    {
        builder.Property(s => s.ReceiverName).HasMaxLength(100);
        builder.Property(s => s.PodPhotoUrl).HasMaxLength(300);

        builder.HasOne(s => s.Trip).WithMany(t => t.Stops)
               .HasForeignKey(s => s.TripId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Zone).WithMany()
               .HasForeignKey(s => s.ZoneId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.TripId, s.Sequence }).IsUnique();
    }
}
