namespace EnergyMonitor.Application.DTOs;

public record EquipamentoCreateRequest(
    string Nome,
    string Tipo,
    string Localizacao,
    decimal ConsumoLimiteKwh);

public record EquipamentoUpdateRequest(
    string Nome,
    string Tipo,
    string Localizacao,
    decimal ConsumoLimiteKwh,
    bool Ativo);

public record EquipamentoResponse(
    int Id,
    string Nome,
    string Tipo,
    string Localizacao,
    decimal ConsumoLimiteKwh,
    bool Ativo,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
