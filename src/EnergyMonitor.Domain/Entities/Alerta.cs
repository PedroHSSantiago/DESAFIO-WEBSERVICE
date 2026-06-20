namespace EnergyMonitor.Domain.Entities;

/// <summary>
/// Alerta automático gerado quando uma leitura de consumo ultrapassa
/// o limite configurado para o equipamento.
/// </summary>
public class Alerta
{
    public int Id { get; set; }
    public int EquipamentoId { get; set; }
    public Equipamento? Equipamento { get; set; }

    public int LeituraConsumoId { get; set; }
    public LeituraConsumo? LeituraConsumo { get; set; }

    public string Mensagem { get; set; } = string.Empty;
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
    public bool Resolvido { get; set; } = false;
    public DateTime? ResolvidoEm { get; set; }
}
