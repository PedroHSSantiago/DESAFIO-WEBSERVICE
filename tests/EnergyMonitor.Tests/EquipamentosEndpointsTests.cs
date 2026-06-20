using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EnergyMonitor.Application.DTOs;
using Xunit;

namespace EnergyMonitor.Tests;

public class EquipamentosEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public EquipamentosEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_SemTokenDeAutenticacao_DeveRetornarHttpStatusCode401()
    {
        // Arrange
        var request = "/api/equipamentos";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_ComTokenValido_DeveRetornarHttpStatusCode200()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@email.com";
        var registro = await _client.PostAsJsonAsync(
            "/api/auth/register", new RegisterRequest("Admin Teste", email, "senha123", "Admin"));
        var auth = await registro.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth!.Token);

        var request = "/api/equipamentos?pageNumber=1&pageSize=10";

        // Act
        var response = await _client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
    }

    [Fact]
    public async Task Post_ComUsuarioAdmin_DeveCriarEquipamentoERetornarHttpStatusCode201()
    {
        // Arrange
        var email = $"admin{Guid.NewGuid():N}@email.com";
        var registro = await _client.PostAsJsonAsync(
            "/api/auth/register", new RegisterRequest("Admin Teste", email, "senha123", "Admin"));
        var auth = await registro.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth!.Token);

        var request = "/api/equipamentos";
        var body = new EquipamentoCreateRequest("Iluminação Pátio", "Iluminação", "Pátio Externo", 5m);

        // Act
        var response = await _client.PostAsJsonAsync(request, body);
        var equipamento = await response.Content.ReadFromJsonAsync<EquipamentoResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(equipamento);
        Assert.True(equipamento!.Ativo);
    }
}
