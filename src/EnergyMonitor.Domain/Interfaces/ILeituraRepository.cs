using EnergyMonitor.Domain.Entities;

namespace EnergyMonitor.Domain.Interfaces;

public interface ILeituraRepository
{
    Task<LeituraConsumo?> GetByIdAsync(int id);
    Task<(IReadOnlyList<LeituraConsumo> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, int? equipamentoId, DateTime? dataInicio, DateTime? dataFim);
    Task AddAsync(LeituraConsumo leitura);
    Task<IReadOnlyList<(int EquipamentoId, string Nome, decimal TotalKwh, int Leituras)>> GetConsumoAgrupadoPorEquipamentoAsync(
        DateTime? dataInicio, DateTime? dataFim);
    Task<decimal> GetConsumoTotalAsync(DateTime? dataInicio, DateTime? dataFim);
    Task SaveChangesAsync();
}
