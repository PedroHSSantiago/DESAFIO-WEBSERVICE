namespace EnergyMonitor.Domain.Entities;

public class Equipamento
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty; // Ex: "Ar-condicionado", "Iluminação", "Servidor"
    public string Localizacao { get; set; } = string.Empty; // Ex: "Galpão 1 - Setor A"

    /// <summary>
    /// Limite de consumo (kWh) considerado aceitável por leitura.
    /// Leituras acima disso geram alerta automático.
    /// </summary>
    public decimal ConsumoLimiteKwh { get; set; }

    /// <summary>
    /// Indica se o equipamento está ativo. Pode ser desativado automaticamente
    /// (simulando o desligamento via sensor IoT) quando o consumo excede
    /// fortemente o limite configurado.
    /// </summary>
    public bool Ativo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<LeituraConsumo> Leituras { get; set; } = new List<LeituraConsumo>();
    public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
}
