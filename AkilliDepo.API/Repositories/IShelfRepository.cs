using AkilliDepo.API.Entities;

namespace AkilliDepo.API.Repositories;

public interface IShelfRepository
{
    Task<Shelf?> GetByIdAsync(int id);
    Task<List<Shelf>> GetAllAsync(string companyId, int? warehouseId = null);
    Task<Shelf> AddAsync(Shelf entity);
    Task UpdateAsync(Shelf entity);
}
