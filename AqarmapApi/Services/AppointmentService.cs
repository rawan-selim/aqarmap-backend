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
    private static readonly string[] TimeSlots =
        ["10:00 - 11:00", "12:00 - 13:00", "14:00 - 15:00", "16:00 - 17:00", "18:00 - 19:00"];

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

        if (dto.PreferredDate <= DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException("Please choose a date starting from tomorrow.");

        if (!TimeSlots.Contains(dto.TimeSlot))
            throw new InvalidOperationException("Invalid time slot.");

        var appointment = new ViewingAppointment
        {
            PropertyId = dto.PropertyId,
            UserId = userId,
            PreferredDate = dto.PreferredDate,
            TimeSlot = dto.TimeSlot,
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
            PropertyLocation = property.Neighborhood + ", " + property.City,
            PreferredDate = appointment.PreferredDate,
            TimeSlot = appointment.TimeSlot,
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
            .OrderByDescending(a => a.PreferredDate)
            .Select(a => new AppointmentResponseDto
            {
                Id = a.Id,
                PropertyId = a.PropertyId,
                PropertyTitle = a.Property != null ? a.Property.Title : string.Empty,
                PropertyLocation = a.Property != null ? a.Property.Neighborhood + ", " + a.Property.City : string.Empty,
                PreferredDate = a.PreferredDate,
                TimeSlot = a.TimeSlot,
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