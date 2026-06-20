using EnergyMonitor.Domain.Entities;

namespace EnergyMonitor.Domain.Interfaces;

public interface IAlertaRepository
{
    Task<Alerta?> GetByIdAsync(int id);
    Task<(IReadOnlyList<Alerta> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, bool? resolvido, int? equipamentoId);
    Task AddAsync(Alerta alerta);
    void Update(Alerta alerta);
    Task SaveChangesAsync();
}
