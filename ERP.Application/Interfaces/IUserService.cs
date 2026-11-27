using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;

namespace ERP.Application.Interfaces;

public interface IUserService
{
    Task<Result<IEnumerable<UserDto>>> GetAllAsync();
    Task<Result<UserDto>> AddAsync(UserCreateDto user);
    Task<Result<UserDto>> UpdateAsync(int id, UserUpdateDto user);
}
