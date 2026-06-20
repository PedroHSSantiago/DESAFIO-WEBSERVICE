using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Exceptions;
using EnergyMonitor.Application.Services;
using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;
using Moq;
using Xunit;

namespace EnergyMonitor.Tests;

public class EquipamentoServiceTests
{
    [Fact]
    public async Task CreateAsync_DeveRetornarEquipamentoCriado()
    {
        // Arrange
        var repositoryMock = new Mock<IEquipamentoRepository>();
        repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Equipamento>()))
            .Callback<Equipamento>(e => e.Id = 1)
            .Returns(Task.CompletedTask);

        var service = new EquipamentoService(repositoryMock.Object);
        var request = new EquipamentoCreateRequest("Ar-condicionado Sala 1", "Climatização", "Bloco A", 10m);

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal("Ar-condicionado Sala 1", result.Nome);
        Assert.True(result.Ativo);
        repositoryMock.Verify(r => r.AddAsync(It.IsAny<Equipamento>()), Times.Once);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_QuandoNaoExiste_DeveLancarNotFoundException()
    {
        // Arrange
        var repositoryMock = new Mock<IEquipamentoRepository>();
        repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Equipamento?)null);
        var service = new EquipamentoService(repositoryMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(99));
    }

    [Fact]
    public async Task DeleteAsync_QuandoExiste_DeveRemoverERemoverDoRepositorio()
    {
        // Arrange
        var equipamento = new Equipamento { Id = 5, Nome = "Servidor", Tipo = "TI", Localizacao = "Datacenter", ConsumoLimiteKwh = 20 };
        var repositoryMock = new Mock<IEquipamentoRepository>();
        repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(equipamento);

        var service = new EquipamentoService(repositoryMock.Object);

        // Act
        await service.DeleteAsync(5);

        // Assert
        repositoryMock.Verify(r => r.Remove(equipamento), Times.Once);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
