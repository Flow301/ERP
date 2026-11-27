using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using ERP.Infraestructure.Interfaces;
using MapsterMapper;

namespace ERP.Application.Implementation;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _repository;
    private readonly IMapper _mapper;

    public RoleService(IRoleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<RoleDto>>> GetAllAsync()
    {
        var roles = await _repository.GetAllAsync();

        var data = _mapper.Map<IEnumerable<RoleDto>>(roles);

        var result = Result<IEnumerable<RoleDto>>.Success(data);

        return result;
    }
}
