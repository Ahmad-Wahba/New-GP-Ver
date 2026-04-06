using FluentValidation;

namespace Re3ayaPlus.Application.Features.Auth.Commands.RegisterPatient;

public class RegisterPatientValidator : AbstractValidator<RegisterPatientCommand>
{
    public RegisterPatientValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty().MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain uppercase.")
            .Matches("[0-9]").WithMessage("Password must contain a number.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain special character.");

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\+?[0-9]{7,15}$");
        RuleFor(x => x.Gender).NotEmpty().Must(g => g is "Male" or "Female");
        RuleFor(x => x.DateOfBirth)
            .Must(d => d < DateTime.UtcNow.AddYears(-18))
            .WithMessage("Patient must be at least 18 years old.");
    }
}