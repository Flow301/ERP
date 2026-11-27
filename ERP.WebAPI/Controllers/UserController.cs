using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebAPI.Controllers;

/// <summary>
/// Usuarios: consulta, registro y actualización (incluye activar/desactivar).
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]          // solo Administrador
[ProducesResponseType<Result<object>>(401)]
[ProducesResponseType<Result<object>>(403)]
[ProducesResponseType<Result<object>>(500)]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todos los usuarios, activos e inactivos.
    /// </summary>
    /// <response code="200">Lista de usuarios (sin contraseña).</response>
    [HttpGet]
    [ProducesResponseType<Result<IEnumerable<UserDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _service.GetAllAsync();

        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Registra un usuario nuevo.
    /// </summary>
    /// <remarks>
    /// Login 3–50 caracteres, nombre 3–100, correo válido, contraseña mínimo 8 e idRole existente.
    /// La contraseña se guarda con BCrypt y el usuario nace activo.
    /// </remarks>
    /// <param name="user">Datos del usuario.</param>
    /// <response code="201">Usuario creado.</response>
    /// <response code="400">Datos inválidos o el rol no existe.</response>
    /// <response code="409">El login ya existe.</response>
    [HttpPost]
    [ProducesResponseType<Result<UserDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddAsync([FromBody] UserCreateDto user)
    {
        var result = await _service.AddAsync(user);

        // Sin CreatedAtRoute: no existe GET api/User/{id} al que apunte el Location
        return StatusCode(result.Status, result);
    }

    /// <summary>
    /// Actualiza nombre, correo, rol y estado de un usuario.
    /// </summary>
    /// <remarks>
    /// El login y la contraseña no se modifican. Para desactivar un usuario se envía status = false.
    /// </remarks>
    /// <param name="id" example="2">Id del usuario (de la ruta, nunca del cuerpo).</param>
    /// <param name="user">Datos nuevos del usuario.</param>
    /// <response code="200">Usuario actualizado.</response>
    /// <response code="400">Datos inválidos o el rol no existe.</response>
    /// <response code="404">El usuario no existe.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Result<UserDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<Result<Dictionary<string, string[]>>>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<Result<object>>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] UserUpdateDto user)
    {
        var result = await _service.UpdateAsync(id, user);

        return StatusCode(result.Status, result);
    }
}
