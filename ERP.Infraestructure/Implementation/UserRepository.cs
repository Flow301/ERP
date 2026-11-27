using ERP.Domain.Entities;
using ERP.Infraestructure.Data;
using ERP.Infraestructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infraestructure.Implementation;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    // =====================================================================
    // Login (clase 9-1): NO cambian
    // =====================================================================

    // Busca el usuario por su login. El servicio decide si la contraseña y el estado son válidos.
    public async Task<User?> GetByLoginAsync(string login)
    {
        var result = await _context.Set<User>()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login == login);

        return result;
    }

    // Nombre del rol para el claim "role" del token: Administrador, Vendedor o Cajero
    public async Task<string?> GetRoleNameAsync(int idRole)
    {
        var result = await _context.Set<Role>()
            .Where(r => r.IdRole == idRole)
            .Select(r => r.RoleName)
            .FirstOrDefaultAsync();

        return result;
    }

    // =====================================================================
    // NUEVO: mantenimiento de usuarios
    // =====================================================================

    // Todos los usuarios, también los inactivos (si no, no se podrían volver a activar)
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        var result = await _context.Set<User>()
            .AsNoTracking()
            .Include(u => u.Role)                 // para RoleName
            .OrderBy(u => u.FullName)
            .ToListAsync();

        return result;
    }

    // Lo usa el servicio para devolver el UserDto completo (con RoleName) después de un POST o PUT
    public async Task<User?> GetByIdAsync(int id)
    {
        var result = await _context.Set<User>()
            .AsNoTracking()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.IdUser == id);

        return result;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Set<User>().AnyAsync(u => u.IdUser == id);
    }

    // IdUser es ValueGeneratedNever (igual que en MasterSeeder y DemoData):
    // el repositorio calcula el siguiente número, como DevelopmentSeeder hace con IdInvoice
    public async Task AddAsync(User user)
    {
        user.IdUser = (await _context.Set<User>().MaxAsync(u => (int?)u.IdUser) ?? 0) + 1;

        _context.Set<User>().Add(user);
        await _context.SaveChangesAsync();
    }

    // Actualización parcial: solo se marcan como modificadas las 4 columnas que permite el PUT.
    // Login y Password nunca se incluyen en el UPDATE, aunque en la entidad vengan vacíos.
    public async Task UpdateAsync(User user)
    {
        _context.Set<User>().Attach(user);

        var entry = _context.Entry(user);
        entry.Property(u => u.FullName).IsModified = true;
        entry.Property(u => u.Email).IsModified = true;
        entry.Property(u => u.IdRole).IsModified = true;
        entry.Property(u => u.Status).IsModified = true;

        await _context.SaveChangesAsync();
    }
}
