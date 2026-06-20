namespace EnergyMonitor.Domain.Entities;

/// <summary>
/// Representa uma leitura de consumo enviada por um sensor IoT (simulado)
/// associado a um equipamento monitorado.
/// </summary>
public class LeituraConsumo
{
    public int Id { get; set; }
    public int EquipamentoId { get; set; }
    public Equipamento? Equipamento { get; set; }

    public decimal ConsumoKwh { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
