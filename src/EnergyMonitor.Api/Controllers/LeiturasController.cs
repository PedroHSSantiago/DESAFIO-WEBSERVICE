using EnergyMonitor.Api.Extensions;
using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyMonitor.Api.Controllers;

[ApiController]
[Route("api/leituras")]
[Authorize]
public class LeiturasController : ControllerBase
{
    private readonly ILeituraService _service;
    private readonly IValidator<LeituraCreateRequest> _createValidator;

    public LeiturasController(ILeituraService service, IValidator<LeituraCreateRequest> createValidator)
    {
        _service = service;
        _createValidator = createValidator;
    }

    /// <summary>Lista leituras de consumo de forma paginada, com filtros por equipamento e período.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LeituraResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? equipamentoId = null,
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null)
    {
        var pagination = new PaginationParams { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _service.GetPagedAsync(pagination, equipamentoId, dataInicio, dataFim);
        return Ok(result);
    }

    /// <summary>Obtém uma leitura específica pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LeituraResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Registra uma nova leitura de consumo enviada por um sensor (IoT simulado).
    /// Caso o consumo exceda o limite do equipamento, um alerta automático é gerado;
    /// se exceder fortemente, o equipamento é desativado automaticamente.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(LeituraResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(LeituraCreateRequest request)
    {
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return ValidationProblem(validationResult.ToModelStateDictionary());

        var result = await _service.RegistrarLeituraAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
