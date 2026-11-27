using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebAPI.Controllers;

/// <summary>
/// Categorías: solo consulta (lista y detalle).
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.ProductManagers)]    // Administrador y Vendedor
[ProducesResponseType<Result<object>>(401)]
[ProducesResponseType<Result<object>>(403)]
[ProducesResponseType<Result<object>>(500)]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todas las categorías (ordenadas por nombre).
    /// </summary>
    /// <response code="200">Lista de categorías.</response>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<CategoryListDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Obtiene el detalle de una categoría por su Id.
    /// </summary>
    /// <param name="id" example="1">Id de la categoría.</param>
    /// <response code="200">Datos de la categoría y cantidad de productos.</response>
    /// <response code="404">La categoría no existe.</response>
    [HttpGet("{id:int}", Name = "GetCategoryById")]
    [ProducesResponseType<Result<CategoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }
}
