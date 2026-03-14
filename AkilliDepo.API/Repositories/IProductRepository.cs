using AkilliDepo.API.Entities;

namespace AkilliDepo.API.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetPagedAsync(string companyId, int page, int pageSize, string? search, string? sortBy, bool sortDesc);
    Task<int> GetCountAsync(string companyId, string? search);
    Task<Product> AddAsync(Product entity);
    Task UpdateAsync(Product entity);
    Task<List<Product>> GetAllForSelectAsync(string companyId);
}
