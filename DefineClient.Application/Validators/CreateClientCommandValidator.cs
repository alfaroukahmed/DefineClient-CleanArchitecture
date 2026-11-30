using DefineClientClean.Application.Commands.Clients.CreateClient;
using FluentValidation;

namespace DefineClientClean.Application.Validators;

public class CreateClientCommandValidator
    : AbstractValidator<CreateClientCommand>
{
    public CreateClientCommandValidator()
    { 
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.");  

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("Invalid email.");

        RuleFor(x => x.NationalId)
            .NotEmpty()
            .WithMessage("National ID is required.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters.");

    }
}