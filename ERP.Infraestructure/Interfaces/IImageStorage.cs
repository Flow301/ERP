namespace ERP.Infraestructure.Interfaces;

// Guarda y borra los archivos de imagen en disco (wwwroot/images/products)
public interface IImageStorage
{
    Task<string> SaveAsync(Stream content, string extension);
    void Delete(string fileName);
}
