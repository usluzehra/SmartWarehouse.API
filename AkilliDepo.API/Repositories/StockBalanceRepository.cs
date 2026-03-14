using AkilliDepo.API.Data;
using AkilliDepo.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.API.Repositories;

public class StockBalanceRepository : IStockBalanceRepository
{
    private readonly AppDbContext _context;

    public StockBalanceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StockBalance>> GetPagedAsync(string companyId, int page, int pageSize, string? search, int? warehouseId, string? sortBy, bool sortDesc)
    {
        var query = _context.StockBalances
            .Include(x => x.Product)
            .Include(x => x.Shelf)
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Quantity > 0
                && !x.Product.IsDeleted && !x.Shelf.IsDeleted);

        if (warehouseId.HasValue)
            query = query.Where(x => x.Shelf.WarehouseId == warehouseId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x =>
                x.Product.Name.ToLower().Contains(s) ||
                x.Product.ProductCode.ToLower().Contains(s) ||
                x.Shelf.Code.ToLower().Contains(s));
        }

        query = sortBy?.ToLower() switch
        {
            "productname" => sortDesc ? query.OrderByDescending(x => x.Product.Name) : query.OrderBy(x => x.Product.Name),
            "quantity" => sortDesc ? query.OrderByDescending(x => x.Quantity) : query.OrderBy(x => x.Quantity),
            "shelfcode" => sortDesc ? query.OrderByDescending(x => x.Shelf.Code) : query.OrderBy(x => x.Shelf.Code),
            _ => query.OrderByDescending(x => x.UpdatedAt)
        };

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync(string companyId, string? search, int? warehouseId)
    {
        var query = _context.StockBalances
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Quantity > 0);

        if (warehouseId.HasValue)
            query = query.Where(x => x.Shelf.WarehouseId == warehouseId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x =>
                x.Product.Name.ToLower().Contains(s) ||
                x.Product.ProductCode.ToLower().Contains(s) ||
                x.Shelf.Code.ToLower().Contains(s));
        }

        return await query.CountAsync();
    }

    public async Task<StockBalance?> GetByProductAndShelfAsync(int productId, int shelfId)
    {
        return await _context.StockBalances
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.ProductId == productId && x.ShelfId == shelfId);
    }

    public async Task AddOrUpdateAsync(StockBalance balance)
    {
        var existing = await GetByProductAndShelfAsync(balance.ProductId, balance.ShelfId);
        if (existing != null)
        {
            existing.Quantity = balance.Quantity;
            existing.UpdatedAt = DateTime.UtcNow;
            _context.Entry(existing).State = EntityState.Modified;
        }
        else
        {
            _context.StockBalances.Add(balance);
        }
        await _context.SaveChangesAsync();
    }
}
