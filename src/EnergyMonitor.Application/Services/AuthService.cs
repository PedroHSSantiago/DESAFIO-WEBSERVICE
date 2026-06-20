using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Exceptions;
using EnergyMonitor.Application.Interfaces;
using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;

namespace EnergyMonitor.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUsuarioRepository usuarioRepository, ITokenService tokenService)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegistrarAsync(RegisterRequest request)
    {
        if (await _usuarioRepository.EmailExisteAsync(request.Email))
        {
            throw new AppValidationException("Email", "Este e-mail já está cadastrado.");
        }

        var usuario = new Usuario
        {
            Nome = request.Nome,
            Email = request.Email.ToLowerInvariant(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha),
            Role = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role!
        };

        await _usuarioRepository.AddAsync(usuario);
        await _usuarioRepository.SaveChangesAsync();

        var (token, expiraEm) = _tokenService.GerarToken(usuario);
        return new AuthResponse(token, expiraEm, usuario.Nome, usuario.Email, usuario.Role);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var usuario = await _usuarioRepository.GetByEmailAsync(request.Email.ToLowerInvariant());

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
        {
            throw new UnauthorizedAppException("E-mail ou senha inválidos.");
        }

        var (token, expiraEm) = _tokenService.GerarToken(usuario);
        return new AuthResponse(token, expiraEm, usuario.Nome, usuario.Email, usuario.Role);
    }
}
