using ERP.Domain.DTO;
using ERP.Domain.DTO.PatternResult;
namespace ERP.Application.Interfaces;

public interface ICategoryService
{
    Task<Result<IEnumerable<CategoryListDto>>> GetAllAsync();
}
