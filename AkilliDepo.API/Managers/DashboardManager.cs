using AkilliDepo.API.Data;
using AkilliDepo.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.API.Managers;

public class DashboardManager
{
    private readonly AppDbContext _context;

    public DashboardManager(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(string companyId)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(companyId));

        var totalProducts = await _context.Products.CountAsync(x => x.CompanyId == companyId && !x.IsDeleted);
        var totalWarehouses = await _context.Warehouses.CountAsync(x => x.CompanyId == companyId && !x.IsDeleted);
        var totalShelves = await _context.Shelves.CountAsync(x => x.CompanyId == companyId && !x.IsDeleted);

        var totalEntries = await _context.StockMovements
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.MovementType == 1)
            .SumAsync(x => x.Quantity);

        var totalExits = await _context.StockMovements
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.MovementType == 2)
            .SumAsync(x => x.Quantity);

        var stockLocations = await _context.StockBalances
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Quantity > 0);

        var productStockTotals = await _context.StockBalances
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Quantity > 0)
            .GroupBy(x => x.ProductId)
            .Select(g => new ProductStockTotalDto
            {
                ProductId = g.Key,
                TotalQuantity = g.Sum(x => x.Quantity)
            })
            .ToListAsync();

        return new DashboardSummaryDto
        {
            TotalProducts = totalProducts,
            TotalWarehouses = totalWarehouses,
            TotalShelves = totalShelves,
            TotalStockEntries = totalEntries,
            TotalStockExits = totalExits,
            StockLocationsCount = stockLocations,
            ProductStockTotals = productStockTotals
        };
    }
}
