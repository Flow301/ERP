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

    // =====================================================================
    // READ
    // =====================================================================

    public async Task<Result<IEnumerable<CategoryListDto>>> GetAllAsync()
    {
        var Category = await _repository.GetAllAsync();

        var data = _mapper.Map<IEnumerable<CategoryListDto>>(Category);

        var result = Result<IEnumerable<CategoryListDto>>.Success(data);

        return result;
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category is null)
            return Result<CategoryDto>.Failure(404, "Not Found", $"Category {id} doesn't exist!");

        var data = _mapper.Map<CategoryDto>(category);

        var result = Result<CategoryDto>.Success(data);

        return result;
    }
}
