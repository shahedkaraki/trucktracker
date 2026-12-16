using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.DTOs.Trips;

namespace TruckTracker.Core.Validators
{

    public class CreateTripRequestValidator : AbstractValidator<CreateTripRequest>
    {
        public CreateTripRequestValidator()
        {
            RuleFor(x => x.CustomerId).GreaterThan(0);

            RuleFor(x => x.Reference).NotEmpty().MaximumLength(30);

            RuleFor(x => x.ExpectedArrival)
                .GreaterThan(x => x.PlannedStart)
                .WithMessage("Expected arrival must be after the planned start.");

            RuleFor(x => x.Stops).NotEmpty().WithMessage("A trip needs at least one stop.");

            RuleForEach(x => x.Stops).ChildRules(stop =>
            {
                stop.RuleFor(s => s.ZoneId).GreaterThan(0);
                stop.RuleFor(s => s.Sequence).GreaterThan(0);
            });

            RuleFor(x => x.Stops)
                .Must(stops => stops.Select(s => s.Sequence).Distinct().Count() == stops.Count)
                .When(x => x.Stops is { Count: > 0 })
                .WithMessage("Stop sequence numbers must be unique.");

            RuleFor(x => x.CustomerName).MaximumLength(150);
            RuleFor(x => x.CustomerPhone).MaximumLength(20);

            RuleFor(x => x.CustomerEmail).EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.CustomerEmail));
        }
    }

    public class AssignTripRequestValidator : AbstractValidator<AssignTripRequest>
    {
        public AssignTripRequestValidator()
        {
            RuleFor(x => x.TruckId).GreaterThan(0);
            RuleFor(x => x.DriverId).GreaterThan(0);
        }
    }

    public class CancelTripRequestValidator : AbstractValidator<CancelTripRequest>
    {
        public CancelTripRequestValidator()
        {
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("A cancel reason is required.")
                .MaximumLength(500);
        }
    }
}
