using AkilliDepo.API.Entities;

namespace AkilliDepo.API.Repositories;

public interface IWarehouseRepository
{
    Task<Warehouse?> GetByIdAsync(int id);
    Task<List<Warehouse>> GetAllAsync(string companyId);
    Task<Warehouse> AddAsync(Warehouse entity);
    Task UpdateAsync(Warehouse entity);
}
