using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebAPI.Controllers;

/// <summary>
/// Productos: catálogo, consultas, búsqueda y CRUD con relaciones.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.ProductManagers)]    // Administrador o Vendedor
[ProducesResponseType<Result<object>>(401)]
[ProducesResponseType<Result<object>>(403)]
[ProducesResponseType<Result<object>>(StatusCodes.Status500InternalServerError)]   // aplica a TODAS las acciones
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    // =====================================================================
    // Consultas del laboratorio LINQ
    // =====================================================================

    /// <summary>
    /// Lista todos los productos activos.
    /// </summary>
    /// <response code="200">Lista de productos.</response>
    /// <response code="404">No hay productos activos.</response>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista todos los productos activos en orden descendente.
    /// </summary>
    /// <response code="200">Lista de productos ordenada de forma descendente.</response>
    /// <response code="404">No hay productos activos.</response>
    [HttpGet("SortDesc")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllOrderDescAsync()
    {
        var result = await _service.GetAllOrderDescAsync();

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Busca productos cuyo nombre contiene el texto indicado.
    /// </summary>
    /// <param name="name" example="camisa">Texto a buscar en el nombre del producto.</param>
    /// <response code="200">Productos que coinciden con el texto.</response>
    /// <response code="404">Ningún producto coincide.</response>
    [HttpGet("{name}/Name")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FindByNameAsync(string name)
    {
        var result = await _service.FindByNameAsync(name);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista los productos por páginas.
    /// </summary>
    /// <param name="pageNumber" example="1">Número de página (desde 1).</param>
    /// <param name="pageSize" example="10">Registros por página (1 a 50).</param>
    /// <response code="200">Página de productos con pageNumber, pageSize, totalRecords y totalPages.</response>
    /// <response code="400">pageNumber o pageSize fuera de rango.</response>
    /// <response code="404">La página no tiene productos.</response>
    [HttpGet("{pageNumber}/{pageSize}")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaginationAsync(int pageNumber = 1, int pageSize = 10)
    {
        var result = await _service.GetPaginationAsync(pageNumber, pageSize);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista los productos con precio mayor al indicado.
    /// </summary>
    /// <param name="price" example="100">Precio de referencia.</param>
    /// <response code="200">Productos con precio mayor al indicado.</response>
    /// <response code="404">Ningún producto supera ese precio.</response>
    [HttpGet("{price}/PriceHigher")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPriceAsync(decimal price)
    {
        var result = await _service.GetPriceAsync(price);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Obtiene el detalle de un producto con su categoría, bodega y proveedores.
    /// </summary>
    /// <param name="id" example="1">Id del producto.</param>
    /// <response code="200">Detalle del producto.</response>
    /// <response code="404">El producto no existe o está inactivo.</response>
    [HttpGet("{id:int}", Name = "GetProductById")]
    [ProducesResponseType<Result<ProductDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Cuenta los productos activos.
    /// </summary>
    /// <response code="200">data = cantidad de productos activos.</response>
    [HttpGet("Count")]
    [ProducesResponseType<Result<int>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> CountAsync()
    {
        var result = await _service.CountAsync();

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista los 10 productos de mayor precio.
    /// </summary>
    /// <response code="200">Los 10 productos más caros, de mayor a menor precio.</response>
    /// <response code="404">No hay productos activos.</response>
    [HttpGet("TopPrice")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTop10PriceAsync()
    {
        var result = await _service.GetTop10PriceAsync();

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Indica si existe un producto con la descripción indicada.
    /// </summary>
    /// <param name="description" example="Camisa de algodón manga larga para uso diario">Descripción a buscar.</param>
    /// <response code="200">data = true si existe, false si no.</response>
    [HttpGet("{description}/exists")]
    [ProducesResponseType<Result<bool>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExistsByDescriptionAsync(string description)
    {
        var result = await _service.ExistsByDescriptionAsync(description);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista los productos de una categoría por su Id.
    /// </summary>
    /// <param name="idCategory" example="1">Id de la categoría.</param>
    /// <response code="200">Productos de la categoría; data = [] si no tiene productos.</response>
    [HttpGet("by-category/{idCategory:int}")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategoryAsync(int idCategory)
    {
        var result = await _service.GetByCategoryAsync(idCategory);

        // Categoría sin productos → 200 con [] (no es un error)
        return StatusCode(result.Status, result);
    }

    // =====================================================================
    // LINQ avanzado
    // =====================================================================

    /// <summary>
    /// Lista los productos de las categorías cuyo nombre contiene el texto indicado.
    /// </summary>
    /// <param name="name" example="ropa">Texto a buscar en el nombre de la categoría.</param>
    /// <response code="200">Productos de las categorías encontradas.</response>
    /// <response code="404">Ninguna categoría coincide o no tiene productos.</response>
    [HttpGet("by-category")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCategoryNameAsync([FromQuery] string name)
    {
        var result = await _service.GetByCategoryNameAsync(name);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista los productos de una bodega por su Id.
    /// </summary>
    /// <param name="idWarehouse" example="1">Id de la bodega.</param>
    /// <response code="200">Productos de la bodega.</response>
    /// <response code="404">La bodega no tiene productos.</response>
    [HttpGet("by-warehouse/{idWarehouse:int}")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByWarehouseIdAsync(int idWarehouse)
    {
        var result = await _service.GetByWarehouseIdAsync(idWarehouse);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Lista los productos de las bodegas cuyo nombre contiene el texto indicado.
    /// </summary>
    /// <param name="name" example="sucursal">Texto a buscar en el nombre de la bodega.</param>
    /// <response code="200">Productos de las bodegas encontradas.</response>
    /// <response code="404">Ninguna bodega coincide o no tiene productos.</response>
    [HttpGet("by-warehouse")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByWarehouseNameAsync([FromQuery] string name)
    {
        var result = await _service.GetByWarehouseNameAsync(name);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Estadísticas de productos por categoría.
    /// </summary>
    /// <remarks>
    /// Por cada categoría: cantidad de productos, precio mínimo, máximo y promedio, y valor del inventario.
    /// Se calcula en SQL Server con GroupBy.
    /// </remarks>
    /// <response code="200">Una fila de estadísticas por categoría.</response>
    /// <response code="404">No hay productos activos.</response>
    [HttpGet("stats-by-category")]
    [ProducesResponseType<Result<IEnumerable<CategoryStatsDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatsByCategoryAsync()
    {
        var result = await _service.GetStatsByCategoryAsync();

        return StatusCode(result.Status, result);
    }

    // =====================================================================
    // Búsqueda profesional (6-2)
    // =====================================================================

    /// <summary>
    /// Busca productos con filtros, ordenamiento y paginación.
    /// </summary>
    /// <remarks>
    /// Todos los parámetros son opcionales y se combinan con AND.
    ///
    /// Ejemplo: GET api/Product/search?idCategory=1&amp;minPrice=20&amp;maxPrice=60&amp;sortBy=price&amp;sortDirection=desc&amp;pageNumber=1&amp;pageSize=5
    /// </remarks>
    /// <param name="search">Filtros (name, minPrice, maxPrice, idCategory, idSupplier, status), orden (sortBy, sortDirection) y página (pageNumber, pageSize).</param>
    /// <response code="200">Página de resultados; data = [] si no hay coincidencias.</response>
    /// <response code="400">Algún parámetro no es válido (por ejemplo, sortBy=color o pageSize=100).</response>
    [HttpGet("search")]
    [ProducesResponseType<Result<IEnumerable<ProductListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchAsync([FromQuery] ProductSearchDto search)
    {
        var result = await _service.SearchAsync(search);

        return StatusCode(result.Status, result);
    }

    // =====================================================================
    // CRUD con relaciones
    // =====================================================================

    /// <summary>
    /// Registra un producto con sus proveedores.
    /// </summary>
    /// <remarks>
    /// La categoría, la bodega y los proveedores deben existir. El nombre no se puede repetir.
    /// La imagen se gestiona con POST api/Product/{id}/image (guía 6-2B).
    /// </remarks>
    /// <param name="product">Datos del producto y lista de Ids de proveedores.</param>
    /// <response code="201">Producto creado; Location apunta a GET api/Product/{id}.</response>
    /// <response code="400">Datos inválidos, o una categoría, bodega o proveedor no existe.</response>
    /// <response code="409">Ya existe un producto con ese nombre.</response>
    [HttpPost]
    [ProducesResponseType<Result<ProductDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddAsync([FromBody] ProductCreateDto product)
    {
        var result = await _service.AddAsync(product);

        if (!result.IsSuccess)
            return StatusCode(result.Status, result);

        // 201 Created + encabezado Location: /api/Product/{id}
        return CreatedAtRoute("GetProductById", new { id = result.Data!.IdProduct }, result);
    }

    /// <summary>
    /// Actualiza un producto y sincroniza sus proveedores.
    /// </summary>
    /// <param name="id" example="1">Id del producto (de la ruta, nunca del cuerpo).</param>
    /// <param name="product">Datos nuevos del producto y lista de Ids de proveedores.</param>
    /// <response code="200">Producto actualizado.</response>
    /// <response code="400">Datos inválidos, o una categoría, bodega o proveedor no existe.</response>
    /// <response code="404">El producto no existe o está inactivo.</response>
    /// <response code="409">Otro producto ya tiene ese nombre.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Result<ProductDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] ProductUpdateDto product)
    {
        var result = await _service.UpdateAsync(id, product);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Desactiva un producto (eliminación lógica: Status = false).
    /// </summary>
    /// <remarks>
    /// El producto no se borra de la base: conserva su historial en las facturas.
    /// </remarks>
    /// <param name="id" example="1">Id del producto.</param>
    /// <response code="200">Producto desactivado; data = Id.</response>
    /// <response code="404">El producto no existe o ya estaba inactivo.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType<Result<int>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _service.DeleteAsync(id);

        return StatusCode(result.Status, result);
    }
    /// <summary>
    /// Sube o reemplaza la imagen de un producto.
    /// </summary>
    /// <remarks>
    /// Se envía como multipart/form-data con el campo "file". Formatos: .jpg, .jpeg, .png, .webp. Tamaño máximo: 2 MB.
    /// Si el producto ya tenía imagen, se reemplaza y el archivo anterior se borra.
    /// La imagen queda disponible en /images/products/{nombre}.
    /// </remarks>
    /// <param name="id" example="1">Id del producto.</param>
    /// <param name="file">Archivo de imagen.</param>
    /// <response code="200">Imagen guardada; data = nombre del archivo.</response>
    /// <response code="400">Falta el archivo, está vacío, supera 2 MB o la extensión no es válida.</response>
    /// <response code="404">El producto no existe o está inactivo.</response>
    [HttpPost("{id:int}/image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<Result<string>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadImageAsync(int id, IFormFile file)
    {
        await using var stream = file.OpenReadStream();

        var result = await _service.UploadImageAsync(id, stream, file.FileName, file.Length);

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Quita la imagen de un producto y borra el archivo del servidor.
    /// </summary>
    /// <remarks>
    /// El producto queda sin imagen (image = "" e imageUrl = null). El producto no se elimina.
    /// </remarks>
    /// <param name="id" example="1">Id del producto.</param>
    /// <response code="200">Imagen eliminada; data = Id del producto.</response>
    /// <response code="404">El producto no existe, está inactivo o no tiene imagen.</response>
    [HttpDelete("{id:int}/image")]
    [ProducesResponseType<Result<int>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteImageAsync(int id)
    {
        var result = await _service.DeleteImageAsync(id);

        return StatusCode(result.Status, result);
    }
}