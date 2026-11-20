using ERP.Application.Interfaces;
using ERP.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebAPI.Controllers;

/// <summary>
/// Imagen de un producto: subir y quitar (subrecurso de api/Product/{id}).
/// </summary>
[Route("api/Product")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.ProductManagers)]   // Administrador o Vendedor
[ProducesResponseType<Result<object>>(401)]
[ProducesResponseType<Result<object>>(403)]
[ProducesResponseType<Result<object>>(500)]
public class ProductImageController : ControllerBase
{
    private readonly IProductImageService _service;

    public ProductImageController(IProductImageService service)
    {
        _service = service;
    }

    /// <summary>
    /// Sube o reemplaza la imagen de un producto.
    /// </summary>
    /// <remarks>
    /// multipart/form-data con el campo file. Extensiones: .jpg, .jpeg, .png, .webp; máximo 2 MB.
    /// El servidor guarda el archivo con un nombre GUID en wwwroot/images/products.
    /// </remarks>
    /// <param name="id" example="1">Id del producto.</param>
    /// <param name="file">Archivo de imagen.</param>
    /// <response code="200">Imagen guardada; data = nombre del archivo.</response>
    /// <response code="400">No se envió archivo, la extensión no es válida o supera 2 MB.</response>
    /// <response code="404">El producto no existe o está inactivo.</response>
    [HttpPost("{id:int}/image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<Result<string>>(200)]
    [ProducesResponseType<Result<object>>(400)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> UploadAsync(int id, IFormFile? file)
    {
        await using var content = file?.OpenReadStream();

        var result = await _service.UploadAsync(id, content, file?.FileName, file?.Length ?? 0);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Quita la imagen de un producto; el producto se conserva.
    /// </summary>
    /// <param name="id" example="1">Id del producto.</param>
    /// <response code="200">Imagen eliminada; data = Id.</response>
    /// <response code="404">El producto no existe o está inactivo.</response>
    [HttpDelete("{id:int}/image")]
    [ProducesResponseType<Result<int>>(200)]
    [ProducesResponseType<Result<object>>(404)]
    public async Task<IActionResult> RemoveAsync(int id)
    {
        var result = await _service.RemoveAsync(id);

        return StatusCode(result.Status, result);
    }
}
