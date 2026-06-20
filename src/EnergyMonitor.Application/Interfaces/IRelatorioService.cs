using EnergyMonitor.Application.DTOs;

namespace EnergyMonitor.Application.Interfaces;

public interface IRelatorioService
{
    Task<IReadOnlyList<ConsumoPorEquipamentoResponse>> GetConsumoPorEquipamentoAsync(DateTime? dataInicio, DateTime? dataFim);
    Task<ConsumoTotalResponse> GetConsumoTotalAsync(DateTime? dataInicio, DateTime? dataFim);
}
