using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class EquipamentoUpdateRequestValidator : AbstractValidator<EquipamentoUpdateRequest>
{
    public EquipamentoUpdateRequestValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Tipo).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Localizacao).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ConsumoLimiteKwh).GreaterThan(0);
    }
}
