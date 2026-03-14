using AkilliDepo.API.Entities;

namespace AkilliDepo.API.Repositories;

public interface IStockMovementRepository
{
    Task<StockMovement?> GetByIdAsync(int id);
    Task<List<StockMovement>> GetPagedAsync(string companyId, int page, int pageSize, string? search, int? movementType, DateTime? dateFrom, DateTime? dateTo, string? sortBy, bool sortDesc);
    Task<int> GetCountAsync(string companyId, string? search, int? movementType, DateTime? dateFrom, DateTime? dateTo);
    Task<StockMovement> AddAsync(StockMovement entity);
}
