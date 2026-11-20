using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebAPI.Controllers;

/// <summary>
/// Categorías: catálogo para el formulario de productos.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]   // solo Administrador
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
    /// Lista todas las categorías.
    /// </summary>
    /// <response code="200">Lista de categorías ordenada por nombre.</response>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<CategoryListDto>>>(200)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }
}
