using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;
namespace TruckTracker.Infrastructure.Data.Configurations;
    

public class LocationPingConfiguration : IEntityTypeConfiguration<LocationPing>
{
public void Configure(EntityTypeBuilder<LocationPing> builder)
    {
        builder.HasOne(p => p.Trip).WithMany()
               .HasForeignKey(p => p.TripId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(p => new { p.TripId, p.RecordedAt });
    }}