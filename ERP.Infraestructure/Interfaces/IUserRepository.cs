using ERP.Domain.Entities;

namespace ERP.Infraestructure.Interfaces;

public interface IUserRepository
{
    // ----- Login (clase 9-1): NO cambian -----
    Task<User?> GetByLoginAsync(string login);
    Task<string?> GetRoleNameAsync(int idRole);

    // ----- NUEVO: mantenimiento de usuarios -----
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
}
