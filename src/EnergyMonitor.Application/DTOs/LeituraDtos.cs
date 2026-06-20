namespace EnergyMonitor.Application.DTOs;

public record LeituraCreateRequest(int EquipamentoId, decimal ConsumoKwh, DateTime? DataHora);

public record LeituraResponse(
    int Id,
    int EquipamentoId,
    string EquipamentoNome,
    decimal ConsumoKwh,
    DateTime DataHora,
    bool GerouAlerta);
