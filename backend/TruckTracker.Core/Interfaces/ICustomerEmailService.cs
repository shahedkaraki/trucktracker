using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

// Brief 5.1: email the customer when the trip starts (tracking link) and when it is delivered.
public interface ICustomerEmailService
{
    Task TripStartedAsync(Trip trip);
    Task TripDeliveredAsync(Trip trip);
}