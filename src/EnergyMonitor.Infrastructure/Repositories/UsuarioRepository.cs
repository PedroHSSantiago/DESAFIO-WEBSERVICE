using EnergyMonitor.Domain.Entities;
using EnergyMonitor.Domain.Interfaces;
using EnergyMonitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyMonitor.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context) => _context = context;

    public async Task<Usuario?> GetByEmailAsync(string email) =>
        await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> EmailExisteAsync(string email) =>
        await _context.Usuarios.AnyAsync(u => u.Email == email.ToLowerInvariant());

    public async Task AddAsync(Usuario usuario) => await _context.Usuarios.AddAsync(usuario);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
