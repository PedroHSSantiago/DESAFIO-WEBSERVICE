using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;

namespace EnergyMonitor.Application.Interfaces;

public interface ILeituraService
{
    Task<PagedResult<LeituraResponse>> GetPagedAsync(
        PaginationParams pagination, int? equipamentoId, DateTime? dataInicio, DateTime? dataFim);
    Task<LeituraResponse> GetByIdAsync(int id);
    Task<LeituraResponse> RegistrarLeituraAsync(LeituraCreateRequest request);
}
