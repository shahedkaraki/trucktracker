using FluentValidation;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Validators;

public class CreateZoneDtoValidator : AbstractValidator<CreateZoneDto>
{
    public CreateZoneDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name cannot exceed 100 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid zone type.")
            .NotEqual(ZoneType.Delivery)
            .WithMessage("Delivery zones must be created through a customer's zones endpoint.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0)
            .WithMessage("Zone radius must be greater than zero.")
            .LessThanOrEqualTo(50000)
            .WithMessage("Zone radius cannot exceed 50,000 metres.");
    }
}

public class CreateDeliveryZoneDtoValidator : AbstractValidator<CreateDeliveryZoneDto>
{
    public CreateDeliveryZoneDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name cannot exceed 100 characters.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0)
            .WithMessage("Zone radius must be greater than zero.")
            .LessThanOrEqualTo(50000)
            .WithMessage("Zone radius cannot exceed 50,000 metres.");
    }
}

public class UpdateZoneDtoValidator : AbstractValidator<UpdateZoneDto>
{
    public UpdateZoneDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Zone name is required.")
            .MaximumLength(100).WithMessage("Zone name cannot exceed 100 characters.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.RadiusMeters)
            .GreaterThan(0)
            .WithMessage("Zone radius must be greater than zero.")
            .LessThanOrEqualTo(50000)
            .WithMessage("Zone radius cannot exceed 50,000 metres.");
    }
}
