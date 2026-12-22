using System.ComponentModel.DataAnnotations;

namespace AqarmapApi.DTOs.Appointments;

// Data sent from the frontend when booking a new appointment
public class CreateAppointmentDto
{
    [Required]
    public int PropertyId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}