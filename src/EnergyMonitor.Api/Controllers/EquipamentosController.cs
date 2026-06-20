using EnergyMonitor.Api.Extensions;
using EnergyMonitor.Application.Common;
using EnergyMonitor.Application.DTOs;
using EnergyMonitor.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyMonitor.Api.Controllers;

[ApiController]
[Route("api/equipamentos")]
[Authorize]
public class EquipamentosController : ControllerBase
{
    private readonly IEquipamentoService _service;
    private readonly IValidator<EquipamentoCreateRequest> _createValidator;
    private readonly IValidator<EquipamentoUpdateRequest> _updateValidator;

    public EquipamentosController(
        IEquipamentoService service,
        IValidator<EquipamentoCreateRequest> createValidator,
        IValidator<EquipamentoUpdateRequest> updateValidator)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>Lista equipamentos de forma paginada, com filtros opcionais por tipo e status.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EquipamentoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? tipo = null,
        [FromQuery] bool? ativo = null)
    {
        var pagination = new PaginationParams { PageNumber = pageNumber, PageSize = pageSize };
        var result = await _service.GetPagedAsync(pagination, tipo, ativo);
        return Ok(result);
    }

    /// <summary>Obtém um equipamento pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EquipamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>Cadastra um novo equipamento monitorado. Restrito a administradores.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(EquipamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(EquipamentoCreateRequest request)
    {
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return ValidationProblem(validationResult.ToModelStateDictionary());

        var result = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Atualiza um equipamento existente. Restrito a administradores.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(EquipamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, EquipamentoUpdateRequest request)
    {
        var validationResult = await _updateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return ValidationProblem(validationResult.ToModelStateDictionary());

        var result = await _service.UpdateAsync(id, request);
        return Ok(result);
    }

    /// <summary>Remove um equipamento. Restrito a administradores.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
