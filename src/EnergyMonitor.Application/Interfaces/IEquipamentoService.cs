using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;

namespace EnergyMonitor.Application.Interfaces;

public interface IEquipamentoService
{
    Task<PagedResult<EquipamentoResponse>> GetPagedAsync(PaginationParams pagination, string? tipo, bool? ativo);
    Task<EquipamentoResponse> GetByIdAsync(int id);
    Task<EquipamentoResponse> CreateAsync(EquipamentoCreateRequest request);
    Task<EquipamentoResponse> UpdateAsync(int id, EquipamentoUpdateRequest request);
    Task DeleteAsync(int id);
}
