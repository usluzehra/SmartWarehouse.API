namespace AkilliDepo.API.Entities;

public class StockBalance
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int ShelfId { get; set; }
    public int Quantity { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Product Product { get; set; } = null!;
    public Shelf Shelf { get; set; } = null!;
}
