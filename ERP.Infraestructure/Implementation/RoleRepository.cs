using ERP.Domain.Entities;
using ERP.Infraestructure.Data;
using ERP.Infraestructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infraestructure.Implementation;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _context;

    public RoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        var result = await _context.Set<Role>()
            .AsNoTracking()
            .OrderBy(r => r.RoleName)
            .ToListAsync();

        return result;
    }

    // Lo usa UserService: 400 si el idRole no existe en la tabla Role
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Set<Role>().AnyAsync(r => r.IdRole == id);
    }
}
