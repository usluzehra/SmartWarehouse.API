using System.ComponentModel.DataAnnotations;
using AkilliDepo.API.DTOs;
using AkilliDepo.API.Managers;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductManager _manager;

    public ProductsController(ProductManager manager)
    {
        _manager = manager;
    }

    [HttpGet("by-company/{companyId}")]
    public async Task<IActionResult> GetPaged([FromRoute] string companyId, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, [FromQuery] string? search = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDesc = false)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var result = await _manager.GetPagedAsync(companyId, page, pageSize, search, sortBy, sortDesc);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("by-company/{companyId}/select")]
    public async Task<IActionResult> GetAllForSelect([FromRoute] string companyId)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var list = await _manager.GetAllForSelectAsync(companyId);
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
            entity.Name,
            entity.ProductCode,
            entity.Description,
            entity.Unit,
            entity.CreatedAt,
            entity.UpdatedAt
        });
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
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
    public async Task<IActionResult> Update([FromBody] ProductUpdateDto dto)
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
    public async Task<IActionResult> Delete([FromBody] ProductDeleteDto dto)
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
