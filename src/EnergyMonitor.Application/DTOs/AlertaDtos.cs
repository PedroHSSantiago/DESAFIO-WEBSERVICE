namespace EnergyMonitor.Application.DTOs;

public record AlertaResponse(
    int Id,
    int EquipamentoId,
    string EquipamentoNome,
    int LeituraConsumoId,
    string Mensagem,
    DateTime DataHora,
    bool Resolvido,
    DateTime? ResolvidoEm);
