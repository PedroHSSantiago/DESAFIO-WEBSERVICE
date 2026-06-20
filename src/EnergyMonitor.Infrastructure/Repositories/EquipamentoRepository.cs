using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;
using EnergyMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.Infrastructure.Repositories;

public class EquipamentoRepository : IEquipamentoRepository
{
    private readonly AppDbContext _context;

    public EquipamentoRepository(AppDbContext context) => _context = context;

    public async Task<Equipamento?> GetByIdAsync(int id) =>
        await _context.Equipamentos.FirstOrDefaultAsync(e => e.Id == id);

    public async Task<(IReadOnlyList<Equipamento> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, string? tipo, bool? ativo)
    {
        var query = _context.Equipamentos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(e => e.Tipo == tipo);

        if (ativo.HasValue)
            query = query.Where(e => e.Ativo == ativo.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(e => e.Nome)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task AddAsync(Equipamento equipamento) =>
        await _context.Equipamentos.AddAsync(equipamento);

    public void Update(Equipamento equipamento) =>
        _context.Equipamentos.Update(equipamento);

    public void Remove(Equipamento equipamento) =>
        _context.Equipamentos.Remove(equipamento);

    public async Task<bool> ExistsAsync(int id) =>
        await _context.Equipamentos.AnyAsync(e => e.Id == id);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
