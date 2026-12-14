using FluentValidation;
using TruckTracker.Core.DTOs.Alerts;

namespace TruckTracker.Core.Validators;

public class ResolveAlertDtoValidator : AbstractValidator<ResolveAlertDto>
{
    public ResolveAlertDtoValidator() =>
        RuleFor(x => x.Note)
            .NotEmpty().WithMessage("A note is required to resolve an alert.")
            .MaximumLength(500).WithMessage("The note can be at most 500 characters.");
}