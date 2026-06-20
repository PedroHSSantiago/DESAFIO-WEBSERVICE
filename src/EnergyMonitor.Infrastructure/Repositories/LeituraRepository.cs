using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;
using EnergyMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.Infrastructure.Repositories;

public class LeituraRepository : ILeituraRepository
{
    private readonly AppDbContext _context;

    public LeituraRepository(AppDbContext context) => _context = context;

    public async Task<LeituraConsumo?> GetByIdAsync(int id) =>
        await _context.Leituras.AsNoTracking()
            .Include(l => l.Equipamento)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<(IReadOnlyList<LeituraConsumo> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, int? equipamentoId, DateTime? dataInicio, DateTime? dataFim)
    {
        var query = _context.Leituras.AsNoTracking().Include(l => l.Equipamento).AsQueryable();

        if (equipamentoId.HasValue)
            query = query.Where(l => l.EquipamentoId == equipamentoId.Value);

        if (dataInicio.HasValue)
            query = query.Where(l => l.DataHora >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(l => l.DataHora <= dataFim.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(l => l.DataHora)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task AddAsync(LeituraConsumo leitura) =>
        await _context.Leituras.AddAsync(leitura);

    public async Task<IReadOnlyList<(int EquipamentoId, string Nome, decimal TotalKwh, int Leituras)>>
        GetConsumoAgrupadoPorEquipamentoAsync(DateTime? dataInicio, DateTime? dataFim)
    {
        var query = _context.Leituras.AsNoTracking().AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(l => l.DataHora >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(l => l.DataHora <= dataFim.Value);

        // Agregação executada no banco de dados (GROUP BY), evitando trazer
        // todas as leituras para memória — otimização para grandes volumes.
        var resultado = await query
            .GroupBy(l => new { l.EquipamentoId, l.Equipamento!.Nome })
            .Select(g => new
            {
                g.Key.EquipamentoId,
                g.Key.Nome,
                TotalKwh = g.Sum(x => x.ConsumoKwh),
                Leituras = g.Count()
            })
            .OrderByDescending(x => x.TotalKwh)
            .ToListAsync();

        return resultado.Select(r => (r.EquipamentoId, r.Nome, r.TotalKwh, r.Leituras)).ToList();
    }

    public async Task<decimal> GetConsumoTotalAsync(DateTime? dataInicio, DateTime? dataFim)
    {
        var query = _context.Leituras.AsNoTracking().AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(l => l.DataHora >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(l => l.DataHora <= dataFim.Value);

        return await query.SumAsync(l => (decimal?)l.ConsumoKwh) ?? 0m;
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
