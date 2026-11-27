using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using ERP.Domain.Entities;
using ERP.Infraestructure.Interfaces;
using MapsterMapper;

namespace ERP.Application.Implementation;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repository, IRoleRepository roleRepository, IMapper mapper)
    {
        _repository = repository;
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    // =====================================================================
    // READ
    // =====================================================================

    // Todos los usuarios, también los inactivos
    public async Task<Result<IEnumerable<UserDto>>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();

        var data = _mapper.Map<IEnumerable<UserDto>>(users);

        var result = Result<IEnumerable<UserDto>>.Success(data);

        return result;
    }

    // =====================================================================
    // CREATE
    // =====================================================================

    public async Task<Result<UserDto>> AddAsync(UserCreateDto user)
    {
        // Regla: el login es único → 409
        if (await _repository.GetByLoginAsync(user.Login) is not null)
            return Result<UserDto>.Failure(409, "Conflict", $"Login '{user.Login}' already exists!");

        // Regla: el rol debe existir → 400
        if (!await _roleRepository.ExistsAsync(user.IdRole))
            return Result<UserDto>.Failure(400, "Bad Request", $"Role {user.IdRole} doesn't exist!");

        // DTO de entrada → entidad (Password se ignora en el mapeo: nunca se copia en texto plano)
        var entity = _mapper.Map<User>(user);

        // Contraseña con BCrypt, el mismo método que usa el Seeder (clase 9-1)
        entity.Password = BCrypt.Net.BCrypt.HashPassword(user.Password, workFactor: 12);
        entity.Status = true;                      // todo usuario nuevo nace activo

        await _repository.AddAsync(entity);        // el repositorio asigna IdUser

        // Se vuelve a leer para traer RoleName
        var created = await _repository.GetByIdAsync(entity.IdUser);

        var data = _mapper.Map<UserDto>(created!);

        var result = Result<UserDto>.Success(data, 201, "Created", "Record saved!");

        return result;
    }

    // =====================================================================
    // UPDATE
    // =====================================================================

    public async Task<Result<UserDto>> UpdateAsync(int id, UserUpdateDto user)
    {
        if (!await _repository.ExistsAsync(id))
            return Result<UserDto>.Failure(404, "Not Found", $"User {id} doesn't exist!");

        if (!await _roleRepository.ExistsAsync(user.IdRole))
            return Result<UserDto>.Failure(400, "Bad Request", $"Role {user.IdRole} doesn't exist!");

        var entity = _mapper.Map<User>(user);
        entity.IdUser = id;                        // el Id viene de la RUTA, nunca del body

        await _repository.UpdateAsync(entity);     // solo FullName, Email, IdRole y Status

        // Se vuelve a leer para traer Login y RoleName
        var updated = await _repository.GetByIdAsync(id);

        var data = _mapper.Map<UserDto>(updated!);

        var result = Result<UserDto>.Success(data, 200, "OK", "Record updated!");

        return result;
    }
}
