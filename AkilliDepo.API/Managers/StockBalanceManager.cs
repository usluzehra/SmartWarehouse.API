using AkilliDepo.API.DTOs;
using AkilliDepo.API.Repositories;

namespace AkilliDepo.API.Managers;

public class StockBalanceManager
{
    private readonly IStockBalanceRepository _repository;

    public StockBalanceManager(IStockBalanceRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginatedResult<StockBalanceListDto>> GetPagedAsync(string companyId, int page, int pageSize, string? search, int? warehouseId, string? sortBy, bool sortDesc)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(companyId));

        var totalCount = await _repository.GetCountAsync(companyId, search, warehouseId);
        var data = await _repository.GetPagedAsync(companyId, page, pageSize, search, warehouseId, sortBy, sortDesc);
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        return new PaginatedResult<StockBalanceListDto>
        {
            Success = true,
            Data = data.Select(x => new StockBalanceListDto
            {
                Id = x.Id,
                CompanyId = x.CompanyId,
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                ProductCode = x.Product.ProductCode,
                ShelfId = x.ShelfId,
                ShelfCode = x.Shelf.Code,
                ZoneName = x.Shelf.ZoneName,
                Quantity = x.Quantity,
                UpdatedAt = x.UpdatedAt
            }).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }
}
