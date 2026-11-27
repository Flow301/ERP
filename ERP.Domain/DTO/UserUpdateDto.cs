using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.DTO;

/// <summary>
/// Datos para actualizar un usuario (PUT api/User/{id}).
/// Igual que Supplier, el PUT también recibe el estado.
/// El login y la contraseña NO se modifican.
/// </summary>
public class UserUpdateDto
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre completo debe tener entre 3 y 100 caracteres.")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Email { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "El idRole debe ser 1 o mayor.")]
    public int IdRole { get; set; }

    public bool Status { get; set; }
}
