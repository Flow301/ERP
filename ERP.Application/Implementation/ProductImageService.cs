using ERP.Application.Interfaces;
using ERP.Domain.DTO.PatternResult;
using ERP.Infraestructure.Interfaces;

namespace ERP.Application.Implementation;

public class ProductImageService : IProductImageService
{
    // Reglas de la imagen: extensiones permitidas y tamaño máximo (2 MB)
    public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    public const long MaxBytes = 2 * 1024 * 1024;

    private readonly IProductImageRepository _repository;
    private readonly IImageStorage _storage;

    public ProductImageService(IProductImageRepository repository, IImageStorage storage)
    {
        _repository = repository;
        _storage = storage;
    }

    public async Task<Result<string>> UploadAsync(int idProduct, Stream? content, string? fileName, long length)
    {
        // ---------- 1. El archivo (no necesita la base de datos) ----------
        if (content is null || length == 0)
            return Result<string>.Failure(400, "Bad Request", "Debe adjuntar una imagen en el campo file.");

        var extension = Path.GetExtension(fileName ?? "").ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            return Result<string>.Failure(400, "Bad Request",
                $"La imagen debe tener una de estas extensiones: {string.Join(", ", AllowedExtensions)}.");

        if (length > MaxBytes)
            return Result<string>.Failure(400, "Bad Request", "La imagen no puede superar 2 MB.");

        // ---------- 2. El producto ----------
        var (exists, oldImage) = await _repository.GetImageAsync(idProduct);

        if (!exists)
            return Result<string>.Failure(404, "Not Found", $"Product {idProduct} doesn't exist!");

        // ---------- 3. Guardar el archivo nuevo y luego la base ----------
        var newImage = await _storage.SaveAsync(content, extension);

        try
        {
            await _repository.UpdateImageAsync(idProduct, newImage);
        }
        catch
        {
            _storage.Delete(newImage);      // si la base falla, no queda un archivo huérfano
            throw;
        }

        // La imagen anterior ya no la usa nadie
        if (!string.IsNullOrEmpty(oldImage))
            _storage.Delete(oldImage);

        var result = Result<string>.Success(newImage, 200, "OK", "Image saved!");

        return result;
    }

    public async Task<Result<int>> RemoveAsync(int idProduct)
    {
        var (exists, oldImage) = await _repository.GetImageAsync(idProduct);

        if (!exists)
            return Result<int>.Failure(404, "Not Found", $"Product {idProduct} doesn't exist!");

        // Sin imagen se guarda una cadena vacía, igual que al crear un producto sin imagen
        await _repository.UpdateImageAsync(idProduct, string.Empty);

        if (!string.IsNullOrEmpty(oldImage))
            _storage.Delete(oldImage);

        var result = Result<int>.Success(idProduct, 200, "OK", "Image removed!");

        return result;
    }
}
