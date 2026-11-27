namespace ERP.Application.Interfaces;

/// <summary>
/// Guarda y elimina archivos. La capa Application solo conoce esta interfaz:
/// mañana se puede cambiar el disco local por Azure Blob Storage sin tocar el servicio.
/// </summary>
public interface IFileStorageService
{
    Task SaveAsync(Stream content, string fileName);

    void Delete(string fileName);
}
