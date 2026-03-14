using AkilliDepo.API.Data;
using AkilliDepo.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.API.Repositories;

public class ShelfRepository : IShelfRepository
{
    private readonly AppDbContext _context;

    public ShelfRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Shelf?> GetByIdAsync(int id)
    {
        return await _context.Shelves
            .Include(x => x.Warehouse)
            .Where(x => !x.IsDeleted)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Shelf>> GetAllAsync(string companyId, int? warehouseId = null)
    {
        var query = _context.Shelves
            .Include(x => x.Warehouse)
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && !x.Warehouse.IsDeleted);

        if (warehouseId.HasValue)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        return await query.OrderBy(x => x.Warehouse.Name).ThenBy(x => x.Code).ToListAsync();
    }

    public async Task<Shelf> AddAsync(Shelf entity)
    {
        _context.Shelves.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Shelf entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}
