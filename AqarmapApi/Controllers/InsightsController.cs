using AqarmapApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AqarmapApi.Controllers;

[ApiController]
[Route("api/admin/insights")]
[Authorize(Roles = "Admin")]
public class InsightsController : ControllerBase
{
    private readonly IInsightsService _service;

    public InsightsController(IInsightsService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string sortBy = "favorites")
        => Ok(await _service.GetTopAsync(sortBy));
}
