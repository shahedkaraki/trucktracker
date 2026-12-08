using FluentValidation;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Validators;

/// <summary>
/// Validates requests for creating standalone zones that are not associated
/// with a customer, including Warehouse and Restricted zones.
/// Ensures that Delivery zones are created exclusively through the
/// customer-specific endpoint.
/// </summary>
public class CreateZoneDtoValidator : AbstractValidator<CreateZoneDto>
{
    public CreateZoneDtoValidator()
    {
        // Ensures that every zone has a valid, non-empty name within the allowed length.
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name cannot exceed 100 characters.");

        // Ensures that the submitted value represents a defined zone type
        // and prevents Delivery zones from being created without a customer association.
        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid zone type.")
            .NotEqual(ZoneType.Delivery)
            .WithMessage("Delivery zones must be created through a customer's zones endpoint.");

        // Ensures that the latitude represents a valid geographical coordinate.
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        // Ensures that the longitude represents a valid geographical coordinate.
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");

        // Ensures that the zone has a positive radius within the application's maximum limit.
        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0)
            .WithMessage("Zone radius must be greater than zero.")
            .LessThanOrEqualTo(50000)
            .WithMessage("Zone radius cannot exceed 50,000 metres.");
    }
}


/// <summary>
/// Validates requests for creating Delivery zones associated with a specific customer.
/// Ensures that all required geographical and descriptive information is valid
/// before the zone is created through the customer-specific endpoint.
/// </summary>
public class CreateDeliveryZoneDtoValidator : AbstractValidator<CreateDeliveryZoneDto>
{
    public CreateDeliveryZoneDtoValidator()
    {
        // Ensures that the Delivery zone has a valid name within the allowed length.
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name cannot exceed 100 characters.");

        // Ensures that the latitude represents a valid geographical coordinate.
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        // Ensures that the longitude represents a valid geographical coordinate.
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");

        // Ensures that the zone radius is positive and does not exceed the maximum permitted value.
        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0)
            .WithMessage("Zone radius must be greater than zero.")
            .LessThanOrEqualTo(50000)
            .WithMessage("Zone radius cannot exceed 50,000 metres.");
    }
}

/// <summary>
/// Validates requests for updating existing zones.
/// Ensures that the editable zone properties contain valid values while
/// leaving the zone type and customer association unchanged.
/// </summary>
public class UpdateZoneDtoValidator : AbstractValidator<UpdateZoneDto>
{
    public UpdateZoneDtoValidator()
    {
        // Ensures that the updated zone name is not empty and respects the maximum length.
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name cannot exceed 100 characters.");

        // Ensures that the updated latitude represents a valid geographical coordinate.
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        // Ensures that the updated longitude represents a valid geographical coordinate.
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");

        // Ensures that the updated radius remains positive and within the maximum permitted value.
        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0)
            .WithMessage("Zone radius must be greater than zero.")
            .LessThanOrEqualTo(50000)
            .WithMessage("Zone radius cannot exceed 50,000 metres.");
    }
}
