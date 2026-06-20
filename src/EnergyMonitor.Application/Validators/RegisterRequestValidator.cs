using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Senha).NotEmpty().MinimumLength(6)
            .WithMessage("A senha deve ter no mínimo 6 caracteres.");
        RuleFor(x => x.Role)
            .Must(r => r is null || r == "Admin" || r == "User")
            .WithMessage("Role deve ser 'Admin' ou 'User'.");
    }
}
