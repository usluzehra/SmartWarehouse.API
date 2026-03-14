namespace AkilliDepo.API.DTOs;

public class ShelfListDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ShelfCreateDto
{
    public string CompanyId { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
}

public class ShelfUpdateDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
}

public class ShelfDeleteDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
}
