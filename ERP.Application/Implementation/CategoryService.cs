using ERP.Application.Interfaces;
using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
using ERP.Infraestructure.Interfaces;
using MapsterMapper;

namespace ERP.Application.Implementation;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<CategoryListDto>>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        // Category → CategoryListDto: mismos nombres, Mapster los copia solo
        var data = _mapper.Map<IEnumerable<CategoryListDto>>(categories);

        var result = Result<IEnumerable<CategoryListDto>>.Success(data);

        return result;
    }
}
