using AkilliDepo.API.DTOs;
using AkilliDepo.API.Entities;
using AkilliDepo.API.Repositories;

namespace AkilliDepo.API.Managers;

public class StockMovementManager
{
    private readonly IStockMovementRepository _movementRepository;
    private readonly IStockBalanceRepository _balanceRepository;
    private readonly IProductRepository _productRepository;
    private readonly IShelfRepository _shelfRepository;

    public StockMovementManager(
        IStockMovementRepository movementRepository,
        IStockBalanceRepository balanceRepository,
        IProductRepository productRepository,
        IShelfRepository shelfRepository)
    {
        _movementRepository = movementRepository;
        _balanceRepository = balanceRepository;
        _productRepository = productRepository;
        _shelfRepository = shelfRepository;
    }

    public async Task<StockMovement?> GetByIdAsync(int id, string companyId)
    {
        var entity = await _movementRepository.GetByIdAsync(id);
        if (entity == null || entity.CompanyId != companyId) return null;
        return entity;
    }

    public async Task<PaginatedResult<StockMovementListDto>> GetPagedAsync(string companyId, int page, int pageSize, string? search, int? movementType, DateTime? dateFrom, DateTime? dateTo, string? sortBy, bool sortDesc)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(companyId));

        var totalCount = await _movementRepository.GetCountAsync(companyId, search, movementType, dateFrom, dateTo);
        var data = await _movementRepository.GetPagedAsync(companyId, page, pageSize, search, movementType, dateFrom, dateTo, sortBy, sortDesc);
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        return new PaginatedResult<StockMovementListDto>
        {
            Success = true,
            Data = data.Select(MapToList).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<StockMovementListDto?> CreateAsync(StockMovementCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(dto.CompanyId));
        if (dto.Quantity <= 0)
            throw new ArgumentException("Miktar 0'dan büyük olmalıdır.");

        var product = await _productRepository.GetByIdAsync(dto.ProductId);
        if (product == null || product.CompanyId != dto.CompanyId)
            throw new ArgumentException("Ürün bulunamadı.");

        var shelf = await _shelfRepository.GetByIdAsync(dto.ShelfId);
        if (shelf == null || shelf.CompanyId != dto.CompanyId)
            throw new ArgumentException("Raf bulunamadı.");

        if (dto.MovementType == 2) // Çıkış
        {
            var balance = await _balanceRepository.GetByProductAndShelfAsync(dto.ProductId, dto.ShelfId);
            var currentQty = balance?.Quantity ?? 0;
            if (currentQty < dto.Quantity)
                throw new ArgumentException($"Yetersiz stok. Mevcut: {currentQty}");
        }

        var entity = new StockMovement
        {
            CompanyId = dto.CompanyId,
            ProductId = dto.ProductId,
            ShelfId = dto.ShelfId,
            Quantity = dto.Quantity,
            MovementType = dto.MovementType,
            MovementDate = dto.MovementDate,
            ReferenceNo = dto.ReferenceNo,
            Note = dto.Note,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
        var created = await _movementRepository.AddAsync(entity);

        var bal = await _balanceRepository.GetByProductAndShelfAsync(dto.ProductId, dto.ShelfId);
        var existingQty = bal?.Quantity ?? 0;
        var newQty = dto.MovementType == 1
            ? existingQty + dto.Quantity
            : existingQty - dto.Quantity;

        await _balanceRepository.AddOrUpdateAsync(new StockBalance
        {
            CompanyId = dto.CompanyId,
            ProductId = dto.ProductId,
            ShelfId = dto.ShelfId,
            Quantity = newQty,
            IsDeleted = false,
            UpdatedAt = DateTime.UtcNow
        });

        return MapToList(created);
    }

    private static StockMovementListDto MapToList(StockMovement m) => new()
    {
        Id = m.Id,
        CompanyId = m.CompanyId,
        ProductId = m.ProductId,
        ProductName = m.Product.Name,
        ProductCode = m.Product.ProductCode,
        ShelfId = m.ShelfId,
        WarehouseName = m.Shelf.Warehouse?.Name ?? "",
        ShelfCode = m.Shelf.Code,
        Quantity = m.Quantity,
        MovementType = m.MovementType,
        MovementTypeText = m.MovementType == 1 ? "Giriş" : "Çıkış",
        MovementDate = m.MovementDate,
        ReferenceNo = m.ReferenceNo,
        Note = m.Note,
        CreatedAt = m.CreatedAt
    };
}
