using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

public static class CustomerMappingExtensions
{
    public static CustomerResponseDto ToDto(this Customer customer) =>
        new(
            customer.Id,
            customer.Name,
            customer.Phone,
            customer.Email,
            customer.IsActive);
}