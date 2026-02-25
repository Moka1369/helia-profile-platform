using FluentValidation;
using Helia.Application.Features.Users.Dtos;

namespace Helia.Application.Features.Users.Commands.CreateUser;

public class UserValidator : AbstractValidator<UserDto>
{
    public UserValidator()
    {
        Console.WriteLine("✅ CreateUserValidator wurde erstellt.");
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("Vorname ist erforderlich.");
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Nachname ist erforderlich.");
        RuleFor(x => x.Email).NotEmpty().WithMessage("E-Mail ist erforderlich.").EmailAddress().WithMessage("Gültige E-Mail erforderlich.");

    }
}
