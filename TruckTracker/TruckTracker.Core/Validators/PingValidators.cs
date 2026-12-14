using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using static TruckTracker.Core.DTOs.Pings.PingsDtos;

namespace TruckTracker.Core.Validators
{
    public class PingValidators :AbstractValidator<CreatePingDto>
    {
        public PingValidators()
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
            RuleFor(p=>p.SpeedKmh)
                .GreaterThan(0)
                .WithMessage("Speed must be greater than 0 km/h.");
        }
    }
}
