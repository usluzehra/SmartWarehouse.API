namespace AkilliDepo.API.DTOs;

public class ProductListDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ProductCreateDto
{
    public string CompanyId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = "Adet";
}

public class ProductUpdateDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = "Adet";
}

public class ProductDeleteDto
{
    public int Id { get; set; }
    public string CompanyId { get; set; } = string.Empty;
}
