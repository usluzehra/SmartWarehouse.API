using System.ComponentModel.DataAnnotations;
using AkilliDepo.API.DTOs;
using AkilliDepo.API.Managers;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShelvesController : ControllerBase
{
    private readonly ShelfManager _manager;

    public ShelvesController(ShelfManager manager)
    {
        _manager = manager;
    }

    [HttpGet("by-company/{companyId}")]
    public async Task<IActionResult> GetAll([FromRoute] string companyId, [FromQuery] int? warehouseId = null)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var list = await _manager.GetAllAsync(companyId, warehouseId);
            return Ok(list);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("by-id/{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery][Required] string companyId)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            return BadRequest("CompanyId zorunludur.");

        var entity = await _manager.GetByIdAsync(id, companyId);
        if (entity == null || entity.CompanyId != companyId)
            return Forbid();
        return Ok(new
        {
            entity.Id,
            entity.CompanyId,
            entity.WarehouseId,
            entity.Code,
            entity.ZoneName,
            entity.CreatedAt
        });
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShelfCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var result = await _manager.CreateAsync(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShelfUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var result = await _manager.UpdateAsync(dto);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] ShelfDeleteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var success = await _manager.DeleteAsync(dto);
            if (!success)
                return NotFound();
            return Ok(new { success = true });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
