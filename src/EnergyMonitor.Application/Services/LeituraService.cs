using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Exceptions;
using EnergyMonitor.Application.Interfaces;
using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;

namespace EnergyMonitor.Application.Services;

public class LeituraService : ILeituraService
{
    private readonly ILeituraRepository _leituraRepository;
    private readonly IEquipamentoRepository _equipamentoRepository;
    private readonly IAlertaRepository _alertaRepository;

    /// <summary>
    /// Multiplicador acima do limite configurado que simula o gatilho de
    /// desligamento automático do equipamento via sensor IoT.
    /// </summary>
    private const decimal FatorDesligamentoAutomatico = 1.5m;

    public LeituraService(
        ILeituraRepository leituraRepository,
        IEquipamentoRepository equipamentoRepository,
        IAlertaRepository alertaRepository)
    {
        _leituraRepository = leituraRepository;
        _equipamentoRepository = equipamentoRepository;
        _alertaRepository = alertaRepository;
    }

    public async Task<PagedResult<LeituraResponse>> GetPagedAsync(
        PaginationParams pagination, int? equipamentoId, DateTime? dataInicio, DateTime? dataFim)
    {
        var (items, totalCount) = await _leituraRepository.GetPagedAsync(
            pagination.PageNumber, pagination.PageSize, equipamentoId, dataInicio, dataFim);

        return new PagedResult<LeituraResponse>
        {
            Items = items.Select(l => ToResponse(l, false)).ToList(),
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<LeituraResponse> GetByIdAsync(int id)
    {
        var leitura = await _leituraRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Leitura com id {id} não encontrada.");
        return ToResponse(leitura, false);
    }

    public async Task<LeituraResponse> RegistrarLeituraAsync(LeituraCreateRequest request)
    {
        var equipamento = await _equipamentoRepository.GetByIdAsync(request.EquipamentoId)
            ?? throw new NotFoundException($"Equipamento com id {request.EquipamentoId} não encontrado.");

        if (!equipamento.Ativo)
        {
            throw new AppValidationException(
                "EquipamentoId", "Não é possível registrar leituras para um equipamento inativo.");
        }

        var leitura = new LeituraConsumo
        {
            EquipamentoId = equipamento.Id,
            ConsumoKwh = request.ConsumoKwh,
            DataHora = request.DataHora ?? DateTime.UtcNow
        };

        await _leituraRepository.AddAsync(leitura);
        await _leituraRepository.SaveChangesAsync();

        var gerouAlerta = false;

        if (leitura.ConsumoKwh > equipamento.ConsumoLimiteKwh)
        {
            gerouAlerta = true;

            var alerta = new Alerta
            {
                EquipamentoId = equipamento.Id,
                LeituraConsumoId = leitura.Id,
                Mensagem = $"Consumo de {leitura.ConsumoKwh} kWh excedeu o limite de " +
                           $"{equipamento.ConsumoLimiteKwh} kWh configurado para '{equipamento.Nome}'."
            };

            await _alertaRepository.AddAsync(alerta);

            // Simula a integração com sensores IoT: ao detectar consumo muito acima
            // do limite, o equipamento é desligado automaticamente para evitar desperdício.
            if (leitura.ConsumoKwh >= equipamento.ConsumoLimiteKwh * FatorDesligamentoAutomatico)
            {
                equipamento.Ativo = false;
                equipamento.UpdatedAt = DateTime.UtcNow;
                _equipamentoRepository.Update(equipamento);

                alerta.Mensagem += " O equipamento foi desativado automaticamente pelo sistema.";
            }

            await _alertaRepository.SaveChangesAsync();
            await _equipamentoRepository.SaveChangesAsync();
        }

        leitura.Equipamento = equipamento;
        return ToResponse(leitura, gerouAlerta);
    }

    private static LeituraResponse ToResponse(LeituraConsumo l, bool gerouAlerta) => new(
        l.Id,
        l.EquipamentoId,
        l.Equipamento?.Nome ?? string.Empty,
        l.ConsumoKwh,
        l.DataHora,
        gerouAlerta);
}
