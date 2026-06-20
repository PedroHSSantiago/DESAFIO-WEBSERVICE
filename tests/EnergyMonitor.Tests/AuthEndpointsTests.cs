using System.Net;
using System.Net.Http.Json;
using EnergyMonitor.Application.DTOs;
using Xunit;

namespace EnergyMonitor.Tests;

public class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ComDadosValidos_DeveRetornarHttpStatusCode201()
    {
        // Arrange
        var request = "/api/auth/register";
        var body = new RegisterRequest("Usuário Teste", $"teste{Guid.NewGuid():N}@email.com", "senha123", null);

        // Act
        var response = await _client.PostAsJsonAsync(request, body);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode); // Esta linha verifica se o status code é 201
    }

    [Fact]
    public async Task Login_ComCredenciaisValidas_DeveRetornarHttpStatusCode200EToken()
    {
        // Arrange
        var email = $"login{Guid.NewGuid():N}@email.com";
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Usuário Login", email, "senha123", null));
        var request = "/api/auth/login";
        var body = new LoginRequest(email, "senha123");

        // Act
        var response = await _client.PostAsJsonAsync(request, body);
        var conteudo = await response.Content.ReadFromJsonAsync<AuthResponse>();

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        Assert.NotNull(conteudo);
        Assert.False(string.IsNullOrWhiteSpace(conteudo!.Token));
    }

    [Fact]
    public async Task Login_ComSenhaInvalida_DeveRetornarHttpStatusCode401()
    {
        // Arrange
        var email = $"loginerrado{Guid.NewGuid():N}@email.com";
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Usuário", email, "senhaCorreta1", null));
        var request = "/api/auth/login";
        var body = new LoginRequest(email, "senhaErrada1");

        // Act
        var response = await _client.PostAsJsonAsync(request, body);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
