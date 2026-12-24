using FluentValidation;
using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;
using TruckTracker.Core.Mappings;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Infrastructure.Services;
    public class CustomerService(ICustomerRepository customers,
    IValidator<CreateCustomerDto> createValidator,
    IValidator<UpdateCustomerDto> updateValidator) : ICustomerService
    {

    public Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery query) =>
        customers.GetPagedAsync(query);

    public async Task<CustomerResponseDto> GetByIdAsync(int id) =>
        (await customers.GetByIdAsync(id)
            ?? throw new NotFoundException($"Customer {id} was not found."))
            .ToDto();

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
