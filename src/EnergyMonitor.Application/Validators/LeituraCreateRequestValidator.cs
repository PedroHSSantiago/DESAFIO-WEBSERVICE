using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class LeituraCreateRequestValidator : AbstractValidator<LeituraCreateRequest>
{
    public LeituraCreateRequestValidator()
    {
            RuleFor(x => x.EquipamentoId)
                .GreaterThan(0).WithMessage("O ID do equipamento deve ser maior que zero.");
            RuleFor(x => x.ConsumoKwh)
                .GreaterThanOrEqualTo(0).WithMessage("O consumo não pode ser negativo.");
    }
}
