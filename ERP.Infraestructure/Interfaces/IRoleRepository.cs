using ERP.Domain.Entities;

namespace ERP.Infraestructure.Interfaces;

public interface IRoleRepository
{
    Task<IEnumerable<Role>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
