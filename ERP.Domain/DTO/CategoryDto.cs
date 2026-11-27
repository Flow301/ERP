namespace ERP.Domain.DTO;

/// <summary>
/// Detalle de una categoría (GET api/Category/{id}).
/// </summary>
public class CategoryDto
{
    public int IdCategory { get; set; }
    public string? CategoryName { get; set; }

    // Cantidad de productos que pertenecen a la categoría
    public int ProductCount { get; set; }
}
