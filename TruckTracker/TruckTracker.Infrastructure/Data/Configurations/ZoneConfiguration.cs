using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations
{
    public class ZoneConfiguration : IEntityTypeConfiguration<Zone>
    {
        public void Configure(EntityTypeBuilder<Zone> builder)
        {
            builder.Property(z => z.Name).IsRequired().HasMaxLength(100);
            builder.Property(z => z.Type).HasConversion<string>().HasMaxLength(20);
            builder.Property(z => z.Latitude).HasPrecision(10, 7);
            builder.Property(z => z.Longitude).HasPrecision(10, 7);

            builder.HasOne(z => z.Customer)
              .WithMany(c => c.Zones)
              .HasForeignKey(z => z.CustomerId)
              .IsRequired(false)
              .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Zone_CustomerOnlyForDelivery","""
                    
                    ("Type" = 'Delivery' AND "CustomerId" IS NOT NULL)
                    OR("Type" <> 'Delivery' AND "CustomerId" IS NULL)
                    
                    """);

                t.HasCheckConstraint(
                    "CK_Zone_RadiusPositive",
                    "\"RadiusMeters\" > 0");
            });
        }
    }
}
