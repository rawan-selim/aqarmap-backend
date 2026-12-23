using AqarmapApi.Enums;
using AqarmapApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AqarmapApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    // Get properties with optional filters and pagination (8 per page)
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? city,
        [FromQuery] string? neighborhood,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] PropertyStatus? status,
        [FromQuery] int? bedrooms,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 8)
    {
        var result = await _propertyService.GetPropertiesAsync(
            search, city, neighborhood, minPrice, maxPrice, status, bedrooms, pageNumber, pageSize);
        return Ok(result);
    }

    // Get full details for a single property by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var property = await _propertyService.GetPropertyByIdAsync(id);
        if (property == null) return NotFound();
        return Ok(property);
    }
}