using FluentValidation;
using UserService.Domain.Abstractions;

namespace UserService.Application.Validators;

public class UserValidator : AbstractValidator<IUser>
{
    public UserValidator()
    {
        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("Login is required")
            .MaximumLength(100).WithMessage("Login must not exceed 100 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Surname)
            .NotEmpty().WithMessage("Surname is required")
            .MaximumLength(100).WithMessage("Surname must not exceed 100 characters");

        RuleFor(x => x.Age)
            .InclusiveBetween(1, 150).WithMessage("Age must be between 1 and 150");
    }
}