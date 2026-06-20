using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Services;
using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;
using Moq;
using Xunit;

namespace EnergyMonitor.Tests;

public class LeituraServiceTests
{
    private static Equipamento CriarEquipamento(decimal limite, bool ativo = true) => new()
    {
        Id = 1,
        Nome = "Ar-condicionado Sala 1",
        Tipo = "Climatização",
        Localizacao = "Bloco A",
        ConsumoLimiteKwh = limite,
        Ativo = ativo
    };

    [Fact]
    public async Task RegistrarLeituraAsync_ConsumoDentroDoLimite_NaoDeveGerarAlerta()
    {
        // Arrange
        var equipamento = CriarEquipamento(limite: 10m);

        var equipamentoRepo = new Mock<IEquipamentoRepository>();
        equipamentoRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(equipamento);

        var leituraRepo = new Mock<ILeituraRepository>();
        leituraRepo
            .Setup(r => r.AddAsync(It.IsAny<LeituraConsumo>()))
            .Callback<LeituraConsumo>(l => l.Id = 1)
            .Returns(Task.CompletedTask);

        var alertaRepo = new Mock<IAlertaRepository>();

        var service = new LeituraService(leituraRepo.Object, equipamentoRepo.Object, alertaRepo.Object);
        var request = new LeituraCreateRequest(EquipamentoId: 1, ConsumoKwh: 8m, DataHora: null);

        // Act
        var result = await service.RegistrarLeituraAsync(request);

        // Assert
        Assert.False(result.GerouAlerta);
        alertaRepo.Verify(r => r.AddAsync(It.IsAny<Alerta>()), Times.Never);
        Assert.True(equipamento.Ativo);
    }

    [Fact]
    public async Task RegistrarLeituraAsync_ConsumoAcimaDoLimite_DeveGerarAlerta()
    {
        // Arrange
        var equipamento = CriarEquipamento(limite: 10m);

        var equipamentoRepo = new Mock<IEquipamentoRepository>();
        equipamentoRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(equipamento);

        var leituraRepo = new Mock<ILeituraRepository>();
        leituraRepo
            .Setup(r => r.AddAsync(It.IsAny<LeituraConsumo>()))
            .Callback<LeituraConsumo>(l => l.Id = 2)
            .Returns(Task.CompletedTask);

        var alertaRepo = new Mock<IAlertaRepository>();

        var service = new LeituraService(leituraRepo.Object, equipamentoRepo.Object, alertaRepo.Object);
        // 12 kWh > limite de 10 kWh, mas abaixo de 1.5x (15 kWh) -> gera alerta, não desliga.
        var request = new LeituraCreateRequest(EquipamentoId: 1, ConsumoKwh: 12m, DataHora: null);

        // Act
        var result = await service.RegistrarLeituraAsync(request);

        // Assert
        Assert.True(result.GerouAlerta);
        alertaRepo.Verify(r => r.AddAsync(It.IsAny<Alerta>()), Times.Once);
        Assert.True(equipamento.Ativo); // ainda ativo, pois não atingiu o fator de desligamento
    }

    [Fact]
    public async Task RegistrarLeituraAsync_ConsumoMuitoAcimaDoLimite_DeveDesativarEquipamentoAutomaticamente()
    {
        // Arrange
        var equipamento = CriarEquipamento(limite: 10m);

        var equipamentoRepo = new Mock<IEquipamentoRepository>();
        equipamentoRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(equipamento);

        var leituraRepo = new Mock<ILeituraRepository>();
        leituraRepo
            .Setup(r => r.AddAsync(It.IsAny<LeituraConsumo>()))
            .Callback<LeituraConsumo>(l => l.Id = 3)
            .Returns(Task.CompletedTask);

        var alertaRepo = new Mock<IAlertaRepository>();

        var service = new LeituraService(leituraRepo.Object, equipamentoRepo.Object, alertaRepo.Object);
        // 16 kWh >= 1.5 * 10 kWh -> deve simular o desligamento automático via sensor IoT.
        var request = new LeituraCreateRequest(EquipamentoId: 1, ConsumoKwh: 16m, DataHora: null);

        // Act
        var result = await service.RegistrarLeituraAsync(request);

        // Assert
        Assert.True(result.GerouAlerta);
        Assert.False(equipamento.Ativo);
        equipamentoRepo.Verify(r => r.Update(equipamento), Times.Once);
    }

    [Fact]
    public async Task RegistrarLeituraAsync_EquipamentoInativo_DeveLancarAppValidationException()
    {
        // Arrange
        var equipamento = CriarEquipamento(limite: 10m, ativo: false);

        var equipamentoRepo = new Mock<IEquipamentoRepository>();
        equipamentoRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(equipamento);

        var leituraRepo = new Mock<ILeituraRepository>();
        var alertaRepo = new Mock<IAlertaRepository>();

        var service = new LeituraService(leituraRepo.Object, equipamentoRepo.Object, alertaRepo.Object);
        var request = new LeituraCreateRequest(EquipamentoId: 1, ConsumoKwh: 5m, DataHora: null);

        // Act & Assert
        await Assert.ThrowsAsync<EnergyMonitor.Application.Exceptions.AppValidationException>(
            () => service.RegistrarLeituraAsync(request));
    }
}
