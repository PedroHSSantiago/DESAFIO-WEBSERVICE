namespace EnergyMonitor.Application.DTOs;

public record RegisterRequest(string Nome, string Email, string Senha, string? Role);

public record LoginRequest(string Email, string Senha);

public record AuthResponse(string Token, DateTime ExpiraEm, string Nome, string Email, string Role);
