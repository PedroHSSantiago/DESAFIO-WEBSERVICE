using EnergyMonitor.Application.DTOs;
using FluentValidation;

namespace EnergyMonitor.Application.Validators;

public class LeituraCreateRequestValidator : AbstractValidator<LeituraCreateRequest>
{
    public LeituraCreateRequestValidator()
    {
        RuleFor(x => x.EquipamentoId).GreaterThan(0);
        RuleFor(x => x.ConsumoKwh).GreaterThanOrEqualTo(0)
            .WithMessage("O consumo não pode ser negativo.");
        RuleFor(x => x.DataHora)
            .LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5))
            .When(x => x.DataHora.HasValue)
            .WithMessage("A data da leitura não pode estar no futuro.");
    }
}
