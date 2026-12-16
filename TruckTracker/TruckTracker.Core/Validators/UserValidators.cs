using FluentValidation;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Users;

namespace TruckTracker.Core.Validators;

public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(20)
            .Matches(@"^\+?[0-9 \-]{7,20}$")
            .WithMessage("Phone number must contain 7 to 20 digits.");

        RuleFor(x => x.Role)
            .Must(r => Roles.All.Contains(r))
            .WithMessage("Role must be Admin, Dispatcher or Driver.");

        RuleFor(x => x.TemporaryPassword)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.LicenceNumber)
            .MaximumLength(50);
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("The new password must be different.");
    }

}
public class ChangeRoleDtoValidator : AbstractValidator<ChangeRoleDto>
{
    public ChangeRoleDtoValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(r => Roles.All.Contains(r))
            .WithMessage("Role must be Admin, Dispatcher or Driver.");
    }
}