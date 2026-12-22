using System.Security.Claims;
using AqarmapApi.DTOs.Appointments;
using AqarmapApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AqarmapApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // Get logged-in user ID from token
    private int GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return int.Parse(claim!);
    }

    // Get all appointments booked by this user
    [HttpGet("my")]
    public async Task<IActionResult> GetMyAppointments()
    {
        var list = await _appointmentService.GetUserAppointmentsAsync(GetUserId());
        return Ok(list);
    }

    // Create a new appointment for this user
    [HttpPost]
    public async Task<IActionResult> Book([FromBody] CreateAppointmentDto dto)
    {
        try
        {
            var created = await _appointmentService.CreateAppointmentAsync(GetUserId(), dto);
            return CreatedAtAction(nameof(GetMyAppointments), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Change appointment status to canceled instead of deleting it
    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var updated = await _appointmentService.CancelAppointmentAsync(id, GetUserId());
        if (!updated) return NotFound();
        return NoContent();
    }
}