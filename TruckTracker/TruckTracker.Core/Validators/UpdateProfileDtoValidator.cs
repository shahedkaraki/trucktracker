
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
            .MaximumLength(20);

        RuleFor(x => x.LicenceNumber)
            .MaximumLength(50);
    }
}
