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

    // Solo lectura: AsNoTracking evita que EF siga los cambios de las entidades
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Category
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    // El detalle incluye los productos para calcular ProductCount
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Category
            .AsNoTracking()
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.IdCategory == id);
    }
}
