using ERP.Domain.DTO.PatternResult;
namespace ERP.Application.Interfaces;

public interface IProductImageService
{
    Task<Result<string>> UploadAsync(int idProduct, Stream? content, string? fileName, long length);
    Task<Result<int>> RemoveAsync(int idProduct);
}
