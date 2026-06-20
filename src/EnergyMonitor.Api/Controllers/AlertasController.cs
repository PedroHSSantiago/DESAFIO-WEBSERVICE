using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyMonitor.Api.Controllers;

[ApiController]
[Route("api/alertas")]
[Authorize]
public class AlertasController : ControllerBase
{
    private readonly IAlertaService _service;

    public AlertasController(IAlertaService service) => _service = service;

    /// <summary>Lista alertas de forma paginada, com filtros por status e equipamento.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AlertaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? resolvido = null,
        [FromQuery] int? equipamentoId = null)
    {
        var pagination = new PaginationParams { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _service.GetPagedAsync(pagination, resolvido, equipamentoId);
        return Ok(result);
    }

    /// <summary>Obtém um alerta pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AlertaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>Marca um alerta como resolvido.</summary>
    [HttpPatch("{id:int}/resolver")]
    [ProducesResponseType(typeof(AlertaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Resolver(int id)
    {
        var result = await _service.ResolverAsync(id);
        return Ok(result);
    }
}
