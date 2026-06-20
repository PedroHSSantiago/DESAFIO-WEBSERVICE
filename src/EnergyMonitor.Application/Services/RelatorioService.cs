using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Interfaces;
using EnergyMonitor.Domain.Interfaces;

namespace EnergyMonitor.Application.Services;

public class RelatorioService : IRelatorioService
{
    private readonly ILeituraRepository _leituraRepository;

    public RelatorioService(ILeituraRepository leituraRepository)
    {
        _leituraRepository = leituraRepository;
    }

    public async Task<IReadOnlyList<ConsumoPorEquipamentoResponse>> GetConsumoPorEquipamentoAsync(
        DateTime? dataInicio, DateTime? dataFim)
    {
        var dados = await _leituraRepository.GetConsumoAgrupadoPorEquipamentoAsync(dataInicio, dataFim);

        return dados.Select(d => new ConsumoPorEquipamentoResponse(
            d.EquipamentoId,
            d.Nome,
            d.TotalKwh,
            d.Leituras,
            d.Leituras == 0 ? 0 : Math.Round(d.TotalKwh / d.Leituras, 2)
        )).ToList();
    }

    public async Task<ConsumoTotalResponse> GetConsumoTotalAsync(DateTime? dataInicio, DateTime? dataFim)
    {
        var total = await _leituraRepository.GetConsumoTotalAsync(dataInicio, dataFim);
        return new ConsumoTotalResponse(total, dataInicio, dataFim);
    }
}
