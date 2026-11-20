using ERP.Infraestructure.Data;
using ERP.Infraestructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infraestructure.Implementation;

public class ProductImageRepository : IProductImageRepository
{
    private readonly AppDbContext _context;

    public ProductImageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Exists, string? Image)> GetImageAsync(int idProduct)
    {
        var product = await _context.Product
            .AsNoTracking()
            .Where(p => p.IdProduct == idProduct && p.Status)
            .Select(p => new { p.Image })
            .FirstOrDefaultAsync();

        var result = (product is not null, product?.Image);

        return result;
    }

    // Solo cambia la columna Image: un UPDATE directo, sin cargar el producto
    public async Task UpdateImageAsync(int idProduct, string image)
    {
        await _context.Product
            .Where(p => p.IdProduct == idProduct)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Image, image));
    }
}
