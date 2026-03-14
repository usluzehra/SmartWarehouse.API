namespace AkilliDepo.API.Entities;

public class Shelf
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<StockBalance> StockBalances { get; set; } = new List<StockBalance>();
}
