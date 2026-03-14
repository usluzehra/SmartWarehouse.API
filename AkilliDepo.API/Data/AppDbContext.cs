using AkilliDepo.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace AkilliDepo.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.HasIndex(x => new { x.CompanyId, x.ProductCode });
        });
        modelBuilder.Entity<Warehouse>(e =>
        {
            e.HasIndex(x => new { x.CompanyId, x.Code });
        });
        modelBuilder.Entity<Shelf>(e =>
        {
            e.HasIndex(x => new { x.WarehouseId, x.Code });
        });
        modelBuilder.Entity<StockBalance>(e =>
        {
            e.HasIndex(x => new { x.CompanyId, x.ProductId, x.ShelfId }).IsUnique();
        });
    }
}
