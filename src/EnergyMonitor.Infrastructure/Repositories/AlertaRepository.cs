using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;
using EnergyMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.Infrastructure.Repositories;

public class AlertaRepository : IAlertaRepository
{
    private readonly AppDbContext _context;

    public AlertaRepository(AppDbContext context) => _context = context;

    public async Task<Alerta?> GetByIdAsync(int id) =>
        await _context.Alertas.Include(a => a.Equipamento)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<(IReadOnlyList<Alerta> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, bool? resolvido, int? equipamentoId)
    {
        var query = _context.Alertas.AsNoTracking().Include(a => a.Equipamento).AsQueryable();

        if (resolvido.HasValue)
            query = query.Where(a => a.Resolvido == resolvido.Value);

        if (equipamentoId.HasValue)
            query = query.Where(a => a.EquipamentoId == equipamentoId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.DataHora)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task AddAsync(Alerta alerta) => await _context.Alertas.AddAsync(alerta);

    public void Update(Alerta alerta) => _context.Alertas.Update(alerta);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
