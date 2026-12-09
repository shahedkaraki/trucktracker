using FluentValidation;
using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Mappings;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Infrastructure.Services;
    public class CustomerService(ICustomerRepository customers,
    IValidator<CreateCustomerDto> createValidator,
    IValidator<UpdateCustomerDto> updateValidator) : ICustomerService
    {

    /// <summary>
    /// Retrieves all customers and maps them to response DTOs.
    /// </summary>
    public async Task<List<CustomerResponseDto>> GetAllAsync() =>
        (await customers.GetAllAsync())
            .Select(c => c.ToDto())
            .ToList();

    /// <summary>
    /// Retrieves a paginated list of customers from the repository.
    /// </summary>
    public Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery query) =>
        customers.GetPagedAsync(query);


    /// <summary>
    /// Retrieves a customer by ID or throws an exception if not found.
    /// </summary>
    public async Task<CustomerResponseDto> GetByIdAsync(int id) =>
        (await customers.GetByIdAsync(id)
            ?? throw new NotFoundException($"Customer {id} was not found."))
            .ToDto();


    /// <summary>
    /// Validates and creates a new active customer.
    /// </summary>
    public async Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);

        var customer = await customers.CreateAsync(new Customer
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            IsActive = true
        });

        return customer.ToDto();
    }


    /// <summary>
    /// Validates and updates an existing customer's information and status.
    /// </summary>
    public async Task UpdateAsync(int id, UpdateCustomerDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);

        var customer = await customers.GetByIdAsync(id)
            ?? throw new NotFoundException($"Customer {id} was not found.");

        customer.Name = dto.Name.Trim();
        customer.Phone = dto.Phone.Trim();
        customer.Email = dto.Email.Trim().ToLowerInvariant();
        customer.IsActive = dto.IsActive!.Value;

        await customers.UpdateAsync(customer);
    }


    /// <summary>
    /// Deletes a customer only if they have no associated trips.
    /// </summary>
    public async Task DeleteAsync(int id)
    {
        if (await customers.GetByIdAsync(id) is null)
            throw new NotFoundException($"Customer {id} was not found.");

        if (await customers.HasTripsAsync(id))
            throw new ConflictException(
                "This customer has trips and cannot be deleted. Deactivate it instead.");

        await customers.DeleteAsync(id);
    }


}
