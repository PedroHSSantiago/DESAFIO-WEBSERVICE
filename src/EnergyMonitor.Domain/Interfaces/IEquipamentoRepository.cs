using EnergyMonitor.Domain.Entities;

namespace EnergyMonitor.Domain.Interfaces;

public interface IEquipamentoRepository
{
    Task<Equipamento?> GetByIdAsync(int id);
    Task<(IReadOnlyList<Equipamento> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, string? tipo, bool? ativo);
    Task AddAsync(Equipamento equipamento);
    void Update(Equipamento equipamento);
    void Remove(Equipamento equipamento);
    Task<bool> ExistsAsync(int id);
    Task SaveChangesAsync();
}
