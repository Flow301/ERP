using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.DTO;

/// <summary>
/// Datos para registrar un usuario (POST api/User).
/// El Id lo asigna el servidor y todo usuario nuevo nace activo.
/// </summary>
public class UserCreateDto
{
    [Required(ErrorMessage = "El login es obligatorio.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El login debe tener entre 3 y 50 caracteres.")]
    public string Login { get; set; } = null!;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre completo debe tener entre 3 y 100 caracteres.")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    public string Password { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "El idRole debe ser 1 o mayor.")]
    public int IdRole { get; set; }
}
