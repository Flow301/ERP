namespace ERP.Infraestructure.Interfaces;

public interface IProductImageRepository
{
    // Exists = el producto existe y está activo; Image = nombre del archivo actual (o vacío)
    Task<(bool Exists, string? Image)> GetImageAsync(int idProduct);
    Task UpdateImageAsync(int idProduct, string image);
}
