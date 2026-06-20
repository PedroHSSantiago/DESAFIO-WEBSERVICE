namespace EnergyMonitor.Application.DTOs;

public record ConsumoPorEquipamentoResponse(
    int EquipamentoId,
    string Nome,
    decimal TotalKwh,
    int QuantidadeLeituras,
    decimal MediaKwh);

public record ConsumoTotalResponse(decimal TotalKwh, DateTime? DataInicio, DateTime? DataFim);
