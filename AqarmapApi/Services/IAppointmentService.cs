using AqarmapApi.DTOs.Appointments;

namespace AqarmapApi.Services;

// Contract defining appointment operations used by the controller
public interface IAppointmentService
{
    Task<AppointmentResponseDto> CreateAppointmentAsync(int userId, CreateAppointmentDto dto);
    Task<List<AppointmentResponseDto>> GetUserAppointmentsAsync(int userId);
    Task<bool> CancelAppointmentAsync(int appointmentId, int userId);
}