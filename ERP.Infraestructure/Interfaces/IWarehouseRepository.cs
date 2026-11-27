using ERP.Domain.Entities;

namespace ERP.Infraestructure.Interfaces;

public interface IWarehouseRepository
{
    // Lectura
    Task<IEnumerable<Warehouse>> GetAllAsync();
    Task<IEnumerable<Warehouse>> GetPaginationAsync(int pageNumber, int pageSize);
    Task<int> CountAsync();
    Task<Warehouse?> GetByIdAsync(int id);

    // Verificaciones para el servicio
    Task<bool> ExistsAsync(int id);
    Task<bool> HasProductsAsync(int id);

    // Escritura
    Task AddAsync(Warehouse warehouse);
    Task UpdateAsync(Warehouse warehouse);
    Task DeleteAsync(int id);
}