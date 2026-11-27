using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.DTO;

public class WarehouseUpdateDto
{
    [Required, StringLength(100)]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string? WarehouseName { get; set; }

    [StringLength(200)]
    [RegularExpression(@"^[^<>]*$", ErrorMessage = "No se permiten los caracteres < y >.")]
    public string? Address { get; set; }
}