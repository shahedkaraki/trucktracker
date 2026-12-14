using FluentValidation;
using TruckTracker.Core.DTOs.Pings;

namespace TruckTracker.Core.Validators
{
    public class CreatePingDtoValidator : AbstractValidator<CreatePingDto>
    {
        public CreatePingDtoValidator()
        {
            RuleFor(p => p.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90 degrees.");
            RuleFor(p => p.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180 degrees.");
            RuleFor(p => p.SpeedKmh)
                .InclusiveBetween(0,250)
                .WithMessage("Speed must be between 0 and 250 km/h.");
            
        }
    }
}
