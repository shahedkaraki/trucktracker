using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.Property(a => a.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.Message).IsRequired().HasMaxLength(300);
        builder.Property(a => a.ResolutionNote).HasMaxLength(500);

        builder.HasOne(a => a.Trip).WithMany()
               .HasForeignKey(a => a.TripId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.HandledBy).WithMany()
               .HasForeignKey(a => a.HandledById).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => new { a.TripId, a.Type, a.Status });  // 5-minute rule
        builder.HasIndex(a => a.Status);
    }
}
