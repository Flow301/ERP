namespace ERP.Domain.DTO;

/// <summary>
/// Rol (salida). Lo usa React para llenar el combo de roles.
/// </summary>
public class RoleDto
{
    public int IdRole { get; set; }
    public string? RoleName { get; set; }
}
