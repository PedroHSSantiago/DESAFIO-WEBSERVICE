using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Exceptions;
using EnergyMonitor.Application.Interfaces;
using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;

namespace EnergyMonitor.Application.Services;

public class AlertaService : IAlertaService
{
    private readonly IAlertaRepository _repository;

    public AlertaService(IAlertaRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<AlertaResponse>> GetPagedAsync(
        PaginationParams pagination, bool? resolvido, int? equipamentoId)
    {
        var (items, totalCount) = await _repository.GetPagedAsync(
            pagination.PageNumber, pagination.PageSize, resolvido, equipamentoId);

        return new PagedResult<AlertaResponse>
        {
            Items = items.Select(ToResponse).ToList(),
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<AlertaResponse> GetByIdAsync(int id)
    {
        var alerta = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Alerta com id {id} não encontrado.");
        return ToResponse(alerta);
    }

    public async Task<AlertaResponse> ResolverAsync(int id)
    {
        var alerta = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Alerta com id {id} não encontrado.");

        if (alerta.Resolvido)
        {
            throw new AppValidationException("Id", "Este alerta já está resolvido.");
        }

        alerta.Resolvido = true;
        alerta.ResolvidoEm = DateTime.UtcNow;

        _repository.Update(alerta);
        await _repository.SaveChangesAsync();

        return ToResponse(alerta);
    }

    private static AlertaResponse ToResponse(Alerta a) => new(
        a.Id,
        a.EquipamentoId,
        a.Equipamento?.Nome ?? string.Empty,
        a.LeituraConsumoId,
        a.Mensagem,
        a.DataHora,
        a.Resolvido,
        a.ResolvidoEm);
}
