using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

/// <summary>
/// Provides mapping methods for customer entities and DTOs.
/// </summary>
public static class CustomerMappingExtensions
{
    /// <summary>
    /// Maps a customer entity to its response DTO.
    /// </summary>
    public static CustomerResponseDto ToDto(this Customer customer) =>
        new(
            customer.Id,
            customer.Name,
            customer.Phone,
            customer.Email,
            customer.IsActive);
}