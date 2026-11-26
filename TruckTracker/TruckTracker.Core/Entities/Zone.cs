using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Entities
{
    /// <summary>
    /// Represents a geographical zone used for delivery, warehouse, or restricted-area operations.
    /// </summary>
    public class Zone
    {
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the optional identifier of the associated customer.
        /// Required for Delivery zones and null for other zone types.
        /// </summary>
        public int? CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the associated customer, if the zone is customer-specific.
        /// </summary>
        public Customer? Customer { get; set; }
        public string Name { get; set; } = string.Empty;
        public ZoneType Type { get; set; }

        /// <summary>
        /// Gets or sets the geographical latitude of the zone's centre point.
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Gets or sets the geographical longitude of the zone's centre point.
        /// </summary>
        public double Longitude { get; set; }
        public double RadiusMeters { get; set; }
    }
}
