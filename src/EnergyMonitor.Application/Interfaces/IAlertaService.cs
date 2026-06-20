using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;

namespace EnergyMonitor.Application.Interfaces;

public interface IAlertaService
{
    Task<PagedResult<AlertaResponse>> GetPagedAsync(PaginationParams pagination, bool? resolvido, int? equipamentoId);
    Task<AlertaResponse> GetByIdAsync(int id);
    Task<AlertaResponse> ResolverAsync(int id);
}
