using AqarmapApi.DTOs;
using AqarmapApi.Enums;

namespace AqarmapApi.Services;

public interface IAdminService
{
    Task<AdminStatsDto> GetStatsAsync();
    Task<List<PropertyResponseDto>> GetAllPropertiesAsync();
    Task<PropertyResponseDto?> GetPropertyByIdAsync(int id);
    Task<PropertyResponseDto> CreatePropertyAsync(CreatePropertyDto dto);
    Task<PropertyResponseDto?> UpdatePropertyAsync(int id, UpdatePropertyDto dto);
    Task<PropertyResponseDto?> UpdatePropertyStatusAsync(int id, PropertyStatus status);
    Task<bool> DeletePropertyAsync(int id);
    Task<List<AdminAppointmentDto>> GetAllAppointmentsAsync();
    Task<AdminAppointmentDto?> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status);
}