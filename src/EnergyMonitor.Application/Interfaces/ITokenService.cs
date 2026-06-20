using EnergyMonitor.Domain.Entities;

namespace EnergyMonitor.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) GerarToken(Usuario usuario);
}
