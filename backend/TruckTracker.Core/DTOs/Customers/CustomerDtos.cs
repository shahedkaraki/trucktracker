
namespace TruckTracker.Core.DTOs.Customers;

public record CreateCustomerDto(
    string Name,
    string Phone,
    string Email);

public record UpdateCustomerDto(
    string Name,
    string Phone,
    string Email,
    bool? IsActive);

public record CustomerResponseDto(
    int Id,
    string Name,
    string Phone,
    string Email,
    bool IsActive);
