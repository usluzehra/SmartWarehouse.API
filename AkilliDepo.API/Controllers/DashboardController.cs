using System.ComponentModel.DataAnnotations;
using AkilliDepo.API.Managers;
using Microsoft.AspNetCore.Mvc;

namespace AkilliDepo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly DashboardManager _manager;

    public DashboardController(DashboardManager manager)
    {
        _manager = manager;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery][Required] string companyId)
    {
        if (string.IsNullOrWhiteSpace(companyId))
            return BadRequest("CompanyId zorunludur.");

        try
        {
            var result = await _manager.GetSummaryAsync(companyId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

}
