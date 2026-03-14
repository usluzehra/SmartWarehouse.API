using AkilliDepo.API.Entities;

namespace AkilliDepo.API.Repositories;

public interface IStockBalanceRepository
{
    Task<List<StockBalance>> GetPagedAsync(string companyId, int page, int pageSize, string? search, int? warehouseId, string? sortBy, bool sortDesc);
    Task<int> GetCountAsync(string companyId, string? search, int? warehouseId);
    Task<StockBalance?> GetByProductAndShelfAsync(int productId, int shelfId);
    Task AddOrUpdateAsync(StockBalance balance);
}
