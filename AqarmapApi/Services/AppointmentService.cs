using AqarmapApi.Data;
using AqarmapApi.DTOs.Appointments;
using AqarmapApi.Enums;
using AqarmapApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AqarmapApi.Services;

// Handles database operations and business logic for appointments
public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _context;

    public AppointmentService(AppDbContext context)
    {
        _context = context;
    }

    // Create a new appointment after checking property exists and isn't rented
    public async Task<AppointmentResponseDto> CreateAppointmentAsync(int userId, CreateAppointmentDto dto)
    {
        var property = await _context.Properties.FindAsync(dto.PropertyId)
            ?? throw new KeyNotFoundException("Property not found.");

        if (property.Status == PropertyStatus.Rented)
            throw new InvalidOperationException("Cannot book an appointment for a rented property.");

if (dto.AppointmentDate.ToUniversalTime() <= DateTime.UtcNow)
    throw new InvalidOperationException("Appointment date must be in the future.");
        var appointment = new ViewingAppointment
        {
            PropertyId = dto.PropertyId,
            UserId = userId,
            AppointmentDate = DateTime.SpecifyKind(dto.AppointmentDate, DateTimeKind.Utc),
            Notes = dto.Notes,
            Status = AppointmentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.ViewingAppointments.Add(appointment);
        await _context.SaveChangesAsync();

        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            PropertyId = property.Id,
            PropertyTitle = property.Title,
            PropertyLocation = property.Location,
            AppointmentDate = appointment.AppointmentDate,
            Status = appointment.Status,
            Notes = appointment.Notes,
            CreatedAt = appointment.CreatedAt
        };
    }

    // Get all appointments for a specific user, newest first
    public async Task<List<AppointmentResponseDto>> GetUserAppointmentsAsync(int userId)
    {
        return await _context.ViewingAppointments
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.AppointmentDate)
            .Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                PropertyId = a.PropertyId,
                PropertyTitle = a.Property != null ? a.Property.Title : string.Empty,
                PropertyLocation = a.Property != null ? a.Property.Location : string.Empty,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();
    }

    // Soft-cancel an appointment (marks status as Cancelled instead of deleting)
    public async Task<bool> CancelAppointmentAsync(int appointmentId, int userId)
    {
        var appointment = await _context.ViewingAppointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.UserId == userId);

        if (appointment == null) return false;

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();
        return true;
    }
}