using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Exceptions;
using EnergyMonitor.Application.Interfaces;
using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;

namespace EnergyMonitor.Application.Services;

public class EquipamentoService : IEquipamentoService
{
    private readonly IEquipamentoRepository _repository;

    public EquipamentoService(IEquipamentoRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<EquipamentoResponse>> GetPagedAsync(
        PaginationParams pagination, string? tipo, bool? ativo)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(
            pagination.PageNumber, pagination.PageSize, tipo, ativo);

        return new PagedResult<EquipamentoResponse>
        {
            Items = items.Select(ToResponse).ToList(),
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EquipamentoResponse> GetByIdAsync(int id)
    {
        var equipamento = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Equipamento com id {id} não encontrado.");
        return ToResponse(equipamento);
    }

    public async Task<EquipamentoResponse> CreateAsync(EquipamentoCreateRequest request)
    {
        var equipamento = new Equipamento
        {
            Nome = request.Nome,
            Tipo = request.Tipo,
            Localizacao = request.Localizacao,
            ConsumoLimiteKwh = request.ConsumoLimiteKwh,
            Ativo = true
        };

        await _repository.AddAsync(equipamento);
        await _repository.SaveChangesAsync();

        return ToResponse(equipamento);
    }

    public async Task<EquipamentoResponse> UpdateAsync(int id, EquipamentoUpdateRequest request)
    {
        var equipamento = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Equipamento com id {id} não encontrado.");

        equipamento.Nome = request.Nome;
        equipamento.Tipo = request.Tipo;
        equipamento.Localizacao = request.Localizacao;
        equipamento.ConsumoLimiteKwh = request.ConsumoLimiteKwh;
        equipamento.Ativo = request.Ativo;
        equipamento.UpdatedAt = DateTime.UtcNow;

        _repository.Update(equipamento);
        await _repository.SaveChangesAsync();

        return ToResponse(equipamento);
    }

    public async Task DeleteAsync(int id)
    {
        var equipamento = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Equipamento com id {id} não encontrado.");

        _repository.Remove(equipamento);
        await _repository.SaveChangesAsync();
    }

    private static EquipamentoResponse ToResponse(Equipamento e) => new(
        e.Id, e.Nome, e.Tipo, e.Localizacao, e.ConsumoLimiteKwh, e.Ativo, e.CreatedAt, e.UpdatedAt);
}
