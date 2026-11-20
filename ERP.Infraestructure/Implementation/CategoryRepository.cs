using ERP.Domain.Entities;
using ERP.Infraestructure.Data;
using ERP.Infraestructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infraestructure.Implementation;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    // Lista para el formulario de Producto (solo lectura)
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        var result = await _context.Category
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        return result;
    }
}
