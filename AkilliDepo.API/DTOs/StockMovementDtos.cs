namespace AkilliDepo.API.DTOs;

public class StockMovementListDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int ShelfId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string ShelfCode { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int MovementType { get; set; }
    public string MovementTypeText { get; set; } = string.Empty;
    public DateTime MovementDate { get; set; }
    public string? ReferenceNo { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StockMovementCreateDto
{
    public string CompanyId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int ShelfId { get; set; }
    public int Quantity { get; set; }
    public int MovementType { get; set; } // 1 = Giriş, 2 = Çıkış
    public DateTime MovementDate { get; set; }
    public string? ReferenceNo { get; set; }
    public string? Note { get; set; }
}
