
using ERP.Application.Interfaces;

namespace ERP.Application.Implementation;

/// <summary>
/// Guarda los archivos en una carpeta del servidor (wwwroot/images/products).
/// </summary>
public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(string rootPath)
    {
        _rootPath = rootPath;
        Directory.CreateDirectory(_rootPath);          // si la carpeta ya existe, no hace nada
    }

    public async Task SaveAsync(Stream content, string fileName)
    {
        var path = BuildPath(fileName);

        await using var file = new FileStream(path, FileMode.CreateNew);   // CreateNew: nunca sobrescribe
        await content.CopyToAsync(file);
    }

    public void Delete(string fileName)
    {
        var path = BuildPath(fileName);

        if (File.Exists(path))
            File.Delete(path);
    }

    // Path.GetFileName descarta cualquier carpeta del nombre ("../../appsettings.json" → "appsettings.json"):
    // así nadie puede leer, escribir ni borrar fuera de la carpeta de imágenes
    private string BuildPath(string fileName)
    {
        var result = Path.Combine(_rootPath, Path.GetFileName(fileName));

        return result;
    }
}
