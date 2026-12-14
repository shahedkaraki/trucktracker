using FluentValidation;
using TruckTracker.Core.DTOs.Alerts;

namespace TruckTracker.Core.Validators;

public class ResolveAlertDtoValidator : AbstractValidator<ResolveAlertDto>
{
    public ResolveAlertDtoValidator() =>
        RuleFor(x => x.Note)
            .NotEmpty()
            .MaximumLength(500)
            .WithMessage("A note is required to resolve an alert.");
}