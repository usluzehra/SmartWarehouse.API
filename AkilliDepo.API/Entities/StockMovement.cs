namespace AkilliDepo.API.Entities;

public class StockMovement
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int ShelfId { get; set; }
    public int Quantity { get; set; }
    public int MovementType { get; set; } // 1 = Giriş, 2 = Çıkış
    public DateTime MovementDate { get; set; }
    public string? ReferenceNo { get; set; }
    public string? Note { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }

    public Product Product { get; set; } = null!;
    public Shelf Shelf { get; set; } = null!;
}
