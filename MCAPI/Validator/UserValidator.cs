using FluentValidation;
using MCAPI.Application.DTOs;

namespace MCAPI.Validator
{
    public class UserValidator : AbstractValidator<UserDTO>
    {
        public UserValidator() {
            RuleFor(x => x.Firstname)
         .NotEmpty()
         .WithMessage("First name is required.");

            RuleFor(x => x.Lastname)
                .NotEmpty()
                .WithMessage("Last name is required.");

            RuleFor(x => x.Email)
                .EmailAddress()
                .WithMessage("A valid email address is required.");

            RuleFor(p => p.Password)
                .NotEmpty().WithMessage("Password cannot be empty.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                .MaximumLength(16).WithMessage("Password must not exceed 16 characters.")
                .Matches(@"[A-Z]+").WithMessage("Password must contain at least one uppercase letter.")
                .Matches(@"[a-z]+").WithMessage("Password must contain at least one lowercase letter.")
                .Matches(@"[0-9]+").WithMessage("Password must contain at least one number.")
                .Matches(@"[\!\?\*\.\@]+").WithMessage("Password must contain at least one special character (!?*.@).");
        }
    }
}
