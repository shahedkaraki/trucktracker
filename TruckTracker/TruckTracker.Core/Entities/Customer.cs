namespace TruckTracker.Core.Entities
{
    /// <summary>
    /// Represents a customer company served by the transportation system.
    /// </summary>
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the collection of delivery zones associated with the customer.
        /// </summary>
        public ICollection<Zone> Zones { get; set; } = new List<Zone>();
    }
}
