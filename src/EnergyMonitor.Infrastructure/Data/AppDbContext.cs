using EnergyMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
    public DbSet<LeituraConsumo> Leituras => Set<LeituraConsumo>();
    public DbSet<Alerta> Alertas => Set<Alerta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            e.Property(x => x.SenhaHash).IsRequired();
            e.Property(x => x.Role).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Equipamento>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
            e.Property(x => x.Tipo).HasMaxLength(100).IsRequired();
            e.Property(x => x.Localizacao).HasMaxLength(200).IsRequired();
            e.Property(x => x.ConsumoLimiteKwh).HasColumnType("decimal(18,2)");
            // Índice para otimizar filtros usados na listagem paginada.
            e.HasIndex(x => new { x.Tipo, x.Ativo });
        });

        modelBuilder.Entity<LeituraConsumo>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ConsumoKwh).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Equipamento)
                .WithMany(x => x.Leituras)
                .HasForeignKey(x => x.EquipamentoId)
                .OnDelete(DeleteBehavior.Cascade);
            // Índice composto para acelerar consultas paginadas/relatórios por equipamento e período.
            e.HasIndex(x => new { x.EquipamentoId, x.DataHora });
        });

        modelBuilder.Entity<Alerta>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Mensagem).HasMaxLength(500).IsRequired();
            e.HasOne(x => x.Equipamento)
                .WithMany(x => x.Alertas)
                .HasForeignKey(x => x.EquipamentoId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.LeituraConsumo)
                .WithMany()
                .HasForeignKey(x => x.LeituraConsumoId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.Resolvido);
        });
    }
}
