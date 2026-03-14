using AkilliDepo.API.DTOs;
using AkilliDepo.API.Entities;
using AkilliDepo.API.Repositories;

namespace AkilliDepo.API.Managers;

public class WarehouseManager
{
    private readonly IWarehouseRepository _repository;

    public WarehouseManager(IWarehouseRepository repository)
    {
        _repository = repository;
    }

    public async Task<Warehouse?> GetByIdAsync(int id, string companyId)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null || entity.CompanyId != companyId) return null;
        return entity;
    }

    public async Task<List<WarehouseListDto>> GetAllAsync(string companyId)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(companyId));

        var list = await _repository.GetAllAsync(companyId);
        return list.Select(MapToList).ToList();
    }

    public async Task<WarehouseListDto> CreateAsync(WarehouseCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            throw new ArgumentException("CompanyId zorunludur.", nameof(dto.CompanyId));

        var entity = new Warehouse
        {
            CompanyId = dto.CompanyId,
            Name = dto.Name,
            Code = dto.Code,
            Address = dto.Address,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var created = await _repository.AddAsync(entity);
        return MapToList(created);
    }

    public async Task<WarehouseListDto?> UpdateAsync(WarehouseUpdateDto dto)
    {
        var existing = await _repository.GetByIdAsync(dto.Id);
        if (existing == null) return null;
        if (existing.CompanyId != dto.CompanyId)
            throw new UnauthorizedAccessException("Bu kayıt bu şirkete ait değildir.");

        existing.Name = dto.Name;
        existing.Code = dto.Code;
        existing.Address = dto.Address;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existing);
        return MapToList(existing);
    }

    public async Task<bool> DeleteAsync(WarehouseDeleteDto dto)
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

    private static WarehouseListDto MapToList(Warehouse w) => new()
    {
        Id = w.Id,
        CompanyId = w.CompanyId,
        Name = w.Name,
        Code = w.Code,
        Address = w.Address,
        CreatedAt = w.CreatedAt
    };
}
