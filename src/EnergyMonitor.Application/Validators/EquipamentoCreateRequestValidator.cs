using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class EquipamentoCreateRequestValidator : AbstractValidator<EquipamentoCreateRequest>
{
    public EquipamentoCreateRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Tipo).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Localizacao).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ConsumoLimiteKwh).GreaterThan(0)
            .WithMessage("O limite de consumo deve ser maior que zero.");
    }
}
