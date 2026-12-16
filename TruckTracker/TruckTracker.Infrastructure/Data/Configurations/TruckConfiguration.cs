using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckTracker.Core.Entities;

namespace TruckTracker.Infrastructure.Data.Configurations
{
    public class TruckConfiguration : IEntityTypeConfiguration<Truck>
    {
        public void Configure(EntityTypeBuilder<Truck> builder) 
        {

            builder.Property(t=>t.PlateNumber).IsRequired().HasMaxLength(20);

            builder.HasIndex(t => t.PlateNumber).IsUnique();

            builder.Property(t => t.Model).IsRequired().HasMaxLength(100);

            builder.Property(t => t.CapacityTons).HasPrecision(6,2);

            builder.ToTable(t => t.HasCheckConstraint("CK_Trucks_CapacityTons_Positive",
            "\"CapacityTons\" > 0"));

            builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

            builder.Property(t => t.PhotoUrl).HasMaxLength(300);
        }
    }
}
