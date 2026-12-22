
using FluentValidation;
using TruckTracker.Core.DTOs.Users;

namespace TruckTracker.Core.Validators;

public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
{
    public UpdateProfileDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Full name is required.")
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .MaximumLength(20)
            .Matches(@"^\+?[0-9 \-]{7,20}$")
            .WithMessage("Phone number must contain 7 to 20 digits.");

        RuleFor(x => x.LicenceNumber)
            .MaximumLength(50);
    }
}
