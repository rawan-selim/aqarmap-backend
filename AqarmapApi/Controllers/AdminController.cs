using AqarmapApi.DTOs;
using AqarmapApi.Enums;
using AqarmapApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AqarmapApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsDto>> GetStats()
    {
        var stats = await _adminService.GetStatsAsync();
        return Ok(stats);
    }

    [HttpGet("properties")]
    public async Task<ActionResult<List<PropertyResponseDto>>> GetProperties()
    {
        var properties = await _adminService.GetAllPropertiesAsync();
        return Ok(properties);
    }

    [HttpGet("properties/{id:int}")]
    public async Task<ActionResult<PropertyResponseDto>> GetProperty(int id)
    {
        var property = await _adminService.GetPropertyByIdAsync(id);
        if (property is null) return NotFound();
        return Ok(property);
    }

    [HttpPost("properties")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PropertyResponseDto>> CreateProperty([FromForm] CreatePropertyDto dto)
    {
        try
        {
            var created = await _adminService.CreatePropertyAsync(dto);
            return CreatedAtAction(nameof(GetProperty), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("properties/{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PropertyResponseDto>> UpdateProperty(int id, [FromForm] UpdatePropertyDto dto)
    {
        try
        {
            var updated = await _adminService.UpdatePropertyAsync(id, dto);
            if (updated is null) return NotFound();
            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("properties/{id:int}/status")]
    public async Task<ActionResult<PropertyResponseDto>> UpdatePropertyStatus(int id, [FromBody] UpdatePropertyStatusDto dto)
    {
        var updated = await _adminService.UpdatePropertyStatusAsync(id, dto.Status);
        if (updated is null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("properties/{id:int}")]
    public async Task<IActionResult> DeleteProperty(int id)
    {
        var deleted = await _adminService.DeletePropertyAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpGet("appointments")]
    public async Task<ActionResult<List<AdminAppointmentDto>>> GetAppointments()
    {
        var appointments = await _adminService.GetAllAppointmentsAsync();
        return Ok(appointments);
    }

    [HttpPatch("appointments/{id:int}/status")]
    public async Task<ActionResult<AdminAppointmentDto>> UpdateAppointmentStatus(int id, [FromBody] UpdateAppointmentStatusDto dto)
    {
        if (dto.Status == AppointmentStatus.Pending)
            return BadRequest(new { message = "Status must be Confirmed or Cancelled." });

        var updated = await _adminService.UpdateAppointmentStatusAsync(id, dto.Status);
        if (updated is null) return NotFound();
        return Ok(updated);
    }
}