using AkilliDepo.API.DTOs;
using AkilliDepo.API.Entities;
using AkilliDepo.API.Repositories;

namespace AkilliDepo.API.Managers;

public class ShelfManager
{
    private readonly IShelfRepository _shelfRepository;
    private readonly IWarehouseRepository _warehouseRepository;

    public ShelfManager(IShelfRepository shelfRepository, IWarehouseRepository warehouseRepository)
    {
        _shelfRepository = shelfRepository;
        _warehouseRepository = warehouseRepository;
    }

    public async Task<Shelf?> GetByIdAsync(int id, string companyId)
    {
        var entity = await _shelfRepository.GetByIdAsync(id);
        if (entity == null || entity.CompanyId != companyId) return null;
        return entity;
    }

    public async Task<List<ShelfListDto>> GetAllAsync(string companyId, int? warehouseId = null)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(companyId));

        var list = await _shelfRepository.GetAllAsync(companyId, warehouseId);
        return list.Select(x => MapToList(x)).ToList();
    }

    public async Task<ShelfListDto> CreateAsync(ShelfCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(dto.CompanyId));

        var warehouse = await _warehouseRepository.GetByIdAsync(dto.WarehouseId);
        if (warehouse == null || warehouse.CompanyId != dto.CompanyId)
            throw new ArgumentException("Geçersiz depo.");

        var entity = new Shelf
        {
            CompanyId = dto.CompanyId,
            WarehouseId = dto.WarehouseId,
            Code = dto.Code,
            ZoneName = dto.ZoneName,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var created = await _shelfRepository.AddAsync(entity);
        created.Warehouse = warehouse;
        return MapToList(created);
    }

    public async Task<ShelfListDto?> UpdateAsync(ShelfUpdateDto dto)
    {
        var existing = await _shelfRepository.GetByIdAsync(dto.Id);
        if (existing == null) return null;
        if (existing.CompanyId != dto.CompanyId)
            throw new UnauthorizedAccessException("Bu kayıt bu şirkete ait değildir.");

        existing.WarehouseId = dto.WarehouseId;
        existing.Code = dto.Code;
        existing.ZoneName = dto.ZoneName;
        existing.UpdatedAt = DateTime.UtcNow;

        await _shelfRepository.UpdateAsync(existing);
        return MapToList(existing);
    }

    public async Task<bool> DeleteAsync(ShelfDeleteDto dto)
    {
        var existing = await _shelfRepository.GetByIdAsync(dto.Id);
        if (existing == null) return false;
        if (existing.CompanyId != dto.CompanyId)
            throw new UnauthorizedAccessException("Bu kayıt bu şirkete ait değildir.");

        existing.IsDeleted = true;
        existing.UpdatedAt = DateTime.UtcNow;
        await _shelfRepository.UpdateAsync(existing);
        return true;
    }

    private static ShelfListDto MapToList(Shelf s) => new()
    {
        Id = s.Id,
        CompanyId = s.CompanyId,
        WarehouseId = s.WarehouseId,
        WarehouseName = s.Warehouse?.Name ?? "",
        Code = s.Code,
        ZoneName = s.ZoneName,
        CreatedAt = s.CreatedAt
    };
}
