using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class EquipamentoUpdateRequestValidator : AbstractValidator<EquipamentoUpdateRequest>
{
    public EquipamentoUpdateRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do equipamento é obrigatório.")
            .MaximumLength(150).WithMessage("O nome não pode exceder 150 caracteres.");
        RuleFor(x => x.Tipo)
            .NotEmpty().WithMessage("O tipo de equipamento é obrigatório.")
            .MaximumLength(100).WithMessage("O tipo não pode exceder 100 caracteres.");
        RuleFor(x => x.Localizacao)
            .NotEmpty().WithMessage("A localização é obrigatória.")
            .MaximumLength(200).WithMessage("A localização não pode exceder 200 caracteres.");
        RuleFor(x => x.ConsumoLimiteKwh)
            .GreaterThan(0).WithMessage("O limite de consumo deve ser maior que zero.");
    }
}
