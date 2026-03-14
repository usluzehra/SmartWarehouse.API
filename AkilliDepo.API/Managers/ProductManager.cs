using AkilliDepo.API.DTOs;
using AkilliDepo.API.Entities;
using AkilliDepo.API.Repositories;

namespace AkilliDepo.API.Managers;

public class ProductManager
{
    private readonly IProductRepository _repository;

    public ProductManager(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product?> GetByIdAsync(int id, string companyId)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null || entity.CompanyId != companyId) return null;
        return entity;
    }

    public async Task<PaginatedResult<ProductListDto>> GetPagedAsync(string companyId, int page, int pageSize, string? search, string? sortBy, bool sortDesc)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(companyId));

        var totalCount = await _repository.GetCountAsync(companyId, search);
        var data = await _repository.GetPagedAsync(companyId, page, pageSize, search, sortBy, sortDesc);
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        return new PaginatedResult<ProductListDto>
        {
            Success = true,
            Data = data.Select(MapToList).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<List<ProductListDto>> GetAllForSelectAsync(string companyId)
    {
        var list = await _repository.GetAllForSelectAsync(companyId);
        return list.Select(MapToList).ToList();
    }

    public async Task<ProductListDto> CreateAsync(ProductCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(dto.CompanyId));

        var entity = new Product
        {
            CompanyId = dto.CompanyId,
            Name = dto.Name,
            ProductCode = dto.ProductCode,
            Description = dto.Description,
            Unit = dto.Unit,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var created = await _repository.AddAsync(entity);
        return MapToList(created);
    }

    public async Task<ProductListDto?> UpdateAsync(ProductUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(dto.Id);
        if (existing == null) return null;
        if (existing.CompanyId != dto.CompanyId)
            throw new UnauthorizedAccessException("Bu kayıt bu şirkete ait değildir.");

        existing.Name = dto.Name;
        existing.ProductCode = dto.ProductCode;
        existing.Description = dto.Description;
        existing.Unit = dto.Unit;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existing);
        return MapToList(existing);
    }

    public async Task<bool> DeleteAsync(ProductDeleteDto dto)
    {
        var existing = await _repository.GetByIdAsync(dto.Id);
        if (existing == null) return false;
        if (existing.CompanyId != dto.CompanyId)
            throw new UnauthorizedAccessException("Bu kayıt bu şirkete ait değildir.");

        existing.IsDeleted = true;
        existing.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(existing);
        return true;
    }

    private static ProductListDto MapToList(Product p) => new()
    {
        Id = p.Id,
        CompanyId = p.CompanyId,
        Name = p.Name,
        ProductCode = p.ProductCode,
        Description = p.Description,
        Unit = p.Unit,
        CreatedAt = p.CreatedAt
    };
}
