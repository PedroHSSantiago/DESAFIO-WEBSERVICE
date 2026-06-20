using EnergyMonitor.Domain.Entities;

namespace EnergyMonitor.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByEmailAsync(string email);
    Task<bool> EmailExisteAsync(string email);
    Task AddAsync(Usuario usuario);
    Task SaveChangesAsync();
}
