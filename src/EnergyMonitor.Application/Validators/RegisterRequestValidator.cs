using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(150).WithMessage("O nome não pode exceder 150 caracteres.");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail deve ser um endereço válido.")
            .MaximumLength(200).WithMessage("O e-mail não pode exceder 200 caracteres.");
        RuleFor(x => x.Senha)
            .NotEmpty().WithMessage("A senha é obrigatória.")
            .MinimumLength(6).WithMessage("A senha deve ter no mínimo 6 caracteres.");
        RuleFor(x => x.Role)
            .Must(r => r is null || r == "Admin" || r == "User")
            .WithMessage("Role deve ser 'Admin' ou 'User'.");
    }
}
