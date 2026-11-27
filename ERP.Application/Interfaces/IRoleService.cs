using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;

namespace ERP.Application.Interfaces;

public interface IRoleService
{
    Task<Result<IEnumerable<RoleDto>>> GetAllAsync();
}
