
namespace TruckTracker.Core.DTOs.Customers;

/// <summary>
/// Represents the data required to create a customer.
/// </summary>
public record CreateCustomerDto(
    string Name,
    string Phone,
    string Email);

/// <summary>
/// Represents the data required to update a customer's information and status.
/// </summary>
public record UpdateCustomerDto(
    string Name,
    string Phone,
    string Email,
    bool? IsActive);

/// <summary>
/// Represents the customer information returned by the API.
/// </summary>
public record CustomerResponseDto(
    int Id,
    string Name,
    string Phone,
    string Email,
    bool IsActive);
