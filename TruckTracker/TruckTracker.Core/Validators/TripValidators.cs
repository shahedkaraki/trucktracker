using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.DTOs.Trips;

namespace TruckTracker.Core.Validators
{
    // ------------------------------------------------------------------------
    // TRIP VALIDATORS  (Day 1, FR-10 / FR-11 / FR-12)
    //
    // Each class below holds the rules for ONE request DTO from
    // Core/DTOs/Trips/TripRequests.cs, written with FluentValidation.
    //
    // How it fits together:
    //   1. Program.cs calls AddValidatorsFromAssembly(...) on the Core project, so
    //      every public AbstractValidator here is registered automatically.
    //      Nobody needs to edit Program.cs when adding a validator.
    //   2. From day 4 the service asks the validator to check the request
    //      (ValidateAndThrowAsync). If a rule fails, a ValidationException is thrown.
    //   3. GlobalExceptionHandler catches it and returns HTTP 400 with an "errors"
    //      object grouped by field name (for example "Stops": ["A trip needs..."]).
    //
    // IMPORTANT: these validators only check the SHAPE of the request (empty values,
    // lengths, order of dates...). Rules that need the database - "the customer is
    // active", "the zone exists", "the truck is Available" - are checked later in the
    // service layer, because Core validators must not talk to the database.
    // ------------------------------------------------------------------------

    /// <summary>Rules for creating a trip (FR-10).</summary>
    public class CreateTripRequestValidator : AbstractValidator<CreateTripRequest>
    {
        // All rules are declared in the constructor. RuleFor(x => x.Property) selects
        // the field to check; the chained methods are the rules for that field.
        public CreateTripRequestValidator()
        {
            // A real customer id is always 1 or more (ids start at 1 in the database).
            RuleFor(x => x.CustomerId).GreaterThan(0);

            // The reference is required (not null, empty or only spaces) and is limited
            // to 30 characters to match the column size in the database.
            RuleFor(x => x.Reference).NotEmpty().MaximumLength(30);

            // The trip cannot arrive before (or exactly when) it starts.
            // GreaterThan(x => x.PlannedStart) compares this field with ANOTHER field.
            // WithMessage replaces the default text with a clear message for the client.
            RuleFor(x => x.ExpectedArrival)
                .GreaterThan(x => x.PlannedStart)
                .WithMessage("Expected arrival must be after the planned start.");

            // Brief section 5.1: a new trip needs at least one stop.
            // NotEmpty() on a list rejects both null and an empty list.
            RuleFor(x => x.Stops).NotEmpty().WithMessage("A trip needs at least one stop.");

            // RuleForEach runs the rules on EVERY item of the list. Errors are reported
            // with the position, for example "Stops[0].ZoneId".
            RuleForEach(x => x.Stops).ChildRules(stop =>
            {
                stop.RuleFor(s => s.ZoneId).GreaterThan(0);    // a real zone id
                stop.RuleFor(s => s.Sequence).GreaterThan(0);  // route order starts at 1
            });

            // Two stops cannot have the same position in the route.
            // Distinct() removes repeated sequence numbers; if the count after Distinct
            // is smaller than the list size, at least two stops share a number.
            // .When(...) runs this rule only if Stops is not null and has items,
            // otherwise stops.Select(...) would crash on a null list.
            // "is { Count: > 0 }" is a C# pattern meaning "not null AND Count > 0".
            RuleFor(x => x.Stops)
                .Must(stops => stops.Select(s => s.Sequence).Distinct().Count() == stops.Count)
                .When(x => x.Stops is { Count: > 0 })
                .WithMessage("Stop sequence numbers must be unique.");

            // The three customer contact fields are OPTIONAL (the service copies them
            // from the customer when empty), so they only have length limits here.
            RuleFor(x => x.CustomerName).MaximumLength(150);
            RuleFor(x => x.CustomerPhone).MaximumLength(20);

            // The email format is checked only when a value was sent. Without .When(...)
            // an empty optional email would wrongly fail the format check.
            RuleFor(x => x.CustomerEmail).EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.CustomerEmail));
        }
    }

    /// <summary>
    /// Rules for assigning a truck and a driver to a trip (FR-11). Only the ids are
    /// checked here; whether the truck is Available, the driver is active, or either
    /// is already busy (409 Conflict) is decided in TripService.AssignAsync (day 4).
    /// </summary>
    public class AssignTripRequestValidator : AbstractValidator<AssignTripRequest>
    {
        public AssignTripRequestValidator()
        {
            RuleFor(x => x.TruckId).GreaterThan(0);
            RuleFor(x => x.DriverId).GreaterThan(0);
        }
    }

    /// <summary>Rules for cancelling a trip (brief section 5.1: the reason is required).</summary>
    public class CancelTripRequestValidator : AbstractValidator<CancelTripRequest>
    {
        public CancelTripRequestValidator()
        {
            // WithMessage sits right after NotEmpty() because FluentValidation applies a
            // message only to the rule written just before it. If it were placed after
            // MaximumLength, an empty reason would show the default text instead.
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("A cancel reason is required.")
                .MaximumLength(500);
        }
    }
}
