namespace ERP.Domain.DTO;

/// <summary>
/// Usuario (salida). Nunca incluye Password.
/// </summary>
public class UserDto
{
    public int IdUser { get; set; }
    public string? Login { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public int IdRole { get; set; }
    public string? RoleName { get; set; }
    public bool Status { get; set; }
}
