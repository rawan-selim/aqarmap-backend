using System.ComponentModel.DataAnnotations;

namespace AqarmapApi.DTOs.Appointments;

// Data sent from the frontend when booking a new appointment
public class CreateAppointmentDto
{
    [Required]
    public int PropertyId { get; set; }

    [Required]
    public DateOnly PreferredDate { get; set; }
    [Required]
    public string TimeSlot { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Notes { get; set; }
}