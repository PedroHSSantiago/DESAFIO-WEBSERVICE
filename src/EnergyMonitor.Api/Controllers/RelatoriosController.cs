using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyMonitor.Api.Controllers;

[ApiController]
[Route("api/relatorios")]
[Authorize]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _service;

    public RelatoriosController(IRelatorioService service) => _service = service;

    /// <summary>Relatório agregado de consumo total por equipamento, com filtro de período.</summary>
    [HttpGet("consumo-por-equipamento")]
    [ProducesResponseType(typeof(IReadOnlyList<ConsumoPorEquipamentoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsumoPorEquipamento(
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null)
    {
        var result = await _service.GetConsumoPorEquipamentoAsync(dataInicio, dataFim);
        return Ok(result);
    }

    /// <summary>Consumo total agregado de todos os equipamentos, com filtro de período.</summary>
    [HttpGet("consumo-total")]
    [ProducesResponseType(typeof(ConsumoTotalResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsumoTotal(
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null)
    {
        var result = await _service.GetConsumoTotalAsync(dataInicio, dataFim);
        return Ok(result);
    }
}
