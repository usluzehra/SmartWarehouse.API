using AkilliDepo.API.Data;
using AkilliDepo.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.API.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly AppDbContext _context;

    public StockMovementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StockMovement?> GetByIdAsync(int id)
    {
        return await _context.StockMovements
            .Include(x => x.Product)
            .Include(x => x.Shelf)
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<StockMovement>> GetPagedAsync(string companyId, int page, int pageSize, string? search, int? movementType, DateTime? dateFrom, DateTime? dateTo, string? sortBy, bool sortDesc)
    {
        var query = _context.StockMovements
            .Include(x => x.Product)
            .Include(x => x.Shelf).ThenInclude(s => s.Warehouse)
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && !x.Product.IsDeleted && !x.Shelf.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x =>
                x.Product.Name.ToLower().Contains(s) ||
                x.Product.ProductCode.ToLower().Contains(s) ||
                x.Shelf.Code.ToLower().Contains(s) ||
                (x.ReferenceNo != null && x.ReferenceNo.ToLower().Contains(s)));
        }

        if (movementType.HasValue)
            query = query.Where(x => x.MovementType == movementType.Value);

        if (dateFrom.HasValue)
            query = query.Where(x => x.MovementDate >= dateFrom.Value.Date);

        if (dateTo.HasValue)
            query = query.Where(x => x.MovementDate <= dateTo.Value.Date.AddDays(1));

        query = sortBy?.ToLower() switch
        {
            "movementdate" => sortDesc ? query.OrderByDescending(x => x.MovementDate) : query.OrderBy(x => x.MovementDate),
            "productname" => sortDesc ? query.OrderByDescending(x => x.Product.Name) : query.OrderBy(x => x.Product.Name),
            "quantity" => sortDesc ? query.OrderByDescending(x => x.Quantity) : query.OrderBy(x => x.Quantity),
            _ => query.OrderByDescending(x => x.MovementDate)
        };

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync(string companyId, string? search, int? movementType, DateTime? dateFrom, DateTime? dateTo)
    {
        var query = _context.StockMovements
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x =>
                x.Product.Name.ToLower().Contains(s) ||
                x.Product.ProductCode.ToLower().Contains(s) ||
                x.Shelf.Code.ToLower().Contains(s) ||
                (x.ReferenceNo != null && x.ReferenceNo.ToLower().Contains(s)));
        }

        if (movementType.HasValue)
            query = query.Where(x => x.MovementType == movementType.Value);

        if (dateFrom.HasValue)
            query = query.Where(x => x.MovementDate >= dateFrom.Value.Date);

        if (dateTo.HasValue)
            query = query.Where(x => x.MovementDate <= dateTo.Value.Date.AddDays(1));

        return await query.CountAsync();
    }

    public async Task<StockMovement> AddAsync(StockMovement entity)
    {
        _context.StockMovements.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
}
