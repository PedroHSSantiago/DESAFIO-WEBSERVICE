using EnergyMonitor.Application.DTOs;

namespace EnergyMonitor.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegistrarAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
}
