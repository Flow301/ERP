using ERP.Infraestructure.Interfaces;

namespace ERP.Infraestructure.Implementation;

// Guardar archivos en disco depende de una ruta externa, por eso vive en Infraestructure.
public class ImageStorage : IImageStorage
{
    private readonly string _folder;

    public ImageStorage(string folder)
    {
        _folder = folder;
        Directory.CreateDirectory(_folder);
    }

    // El nombre lo genera el servidor (GUID): nunca se usa el nombre que envía el cliente
    public async Task<string> SaveAsync(Stream content, string extension)
    {
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(_folder, fileName);

        await using var file = File.Create(path);
        await content.CopyToAsync(file);

        return fileName;
    }

    public void Delete(string fileName)
    {
        // Path.GetFileName evita salir de la carpeta con rutas como "../"
        var path = Path.Combine(_folder, Path.GetFileName(fileName));

        if (File.Exists(path))
            File.Delete(path);
    }
}
