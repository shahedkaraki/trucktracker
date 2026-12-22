using FluentValidation;
using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Enums;
namespace TruckTracker.Core.Validators;

public class CreateTruckDtoValidator : AbstractValidator<CreateTruckDto>
{
    public CreateTruckDtoValidator()
    {
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CapacityTons).GreaterThan(0).LessThanOrEqualTo(100);
    }
}
public class UpdateTruckDtoValidator : AbstractValidator<UpdateTruckDto>
{
    public UpdateTruckDtoValidator()
    {
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CapacityTons).GreaterThan(0).LessThanOrEqualTo(100);
        RuleFor(x => x.Status).NotEqual(TruckStatus.OnTrip)
                    .WithMessage("OnTrip is set automatically when a trip starts.");
    }
}
