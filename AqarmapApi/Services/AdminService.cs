using AqarmapApi.Data;
using AqarmapApi.DTOs;
using AqarmapApi.Enums;
using AqarmapApi.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AqarmapApi.Services;



public class AdminService : IAdminService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public AdminService(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<AdminStatsDto> GetStatsAsync()
    {
        var properties = await _context.Properties.AsNoTracking().ToListAsync();
        var pendingCount = await _context.ViewingAppointments
            .AsNoTracking()
            .CountAsync(a => a.Status == AppointmentStatus.Pending);

        return new AdminStatsDto
        {
            TotalProperties = properties.Count,
            AvailableProperties = properties.Count(p => p.Status == PropertyStatus.Available),
            RentedProperties = properties.Count(p => p.Status == PropertyStatus.Rented),
            PendingAppointments = pendingCount,
            RentedMonthlyValue = properties
                .Where(p => p.Status == PropertyStatus.Rented)
                .Sum(p => p.Price),
            TotalPortfolioMonthlyValue = properties.Sum(p => p.Price)
        };
    }

    public async Task<List<PropertyResponseDto>> GetAllPropertiesAsync()
    {
        return await _context.Properties
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapToPropertyDto(p))
            .ToListAsync();
    }

    public async Task<PropertyResponseDto?> GetPropertyByIdAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        return property is null ? null : MapToPropertyDto(property);
    }

    public async Task<PropertyResponseDto> CreatePropertyAsync(CreatePropertyDto dto)
    {
        string? imageUrl = null;
        if (dto.Image is not null)
        {
            imageUrl = await SaveImageAsync(dto.Image);
        }

        var property = new Property
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            City = dto.City.Trim(),
Neighborhood = dto.Neighborhood.Trim(),
            Area = dto.Area,
            Bedrooms = dto.Bedrooms,
            Bathrooms = dto.Bathrooms,
            ImageUrl = imageUrl,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow
        };

        _context.Properties.Add(property);
        await _context.SaveChangesAsync();

        return MapToPropertyDto(property);
    }

    public async Task<PropertyResponseDto?> UpdatePropertyAsync(int id, UpdatePropertyDto dto)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null) return null;

        property.Title = dto.Title.Trim();
        property.Description = dto.Description.Trim();
        property.Price = dto.Price;
        property.City = dto.City.Trim();
property.Neighborhood = dto.Neighborhood.Trim();
        property.Area = dto.Area;
        property.Bedrooms = dto.Bedrooms;
        property.Bathrooms = dto.Bathrooms;
        property.Status = dto.Status;

        if (dto.Image is not null)
        {
            DeleteImageFile(property.ImageUrl);
            property.ImageUrl = await SaveImageAsync(dto.Image);
        }

        await _context.SaveChangesAsync();
        return MapToPropertyDto(property);
    }

    public async Task<PropertyResponseDto?> UpdatePropertyStatusAsync(int id, PropertyStatus status)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null) return null;

        property.Status = status;
        await _context.SaveChangesAsync();
        return MapToPropertyDto(property);
    }

    public async Task<bool> DeletePropertyAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null) return false;

        DeleteImageFile(property.ImageUrl);
        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<AdminAppointmentDto>> GetAllAppointmentsAsync()
    {
        return await _context.ViewingAppointments
            .AsNoTracking()
            .Include(a => a.User)
            .Include(a => a.Property)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AdminAppointmentDto
            {
                Id = a.Id,
                UserId = a.UserId,
                ClientName = a.User.FullName,
                ClientEmail = a.User.Email,
                ClientPhone = a.User.PhoneNumber,
                PropertyId = a.PropertyId,
                PropertyTitle = a.Property.Title,
                PropertyLocation = a.Property.Neighborhood + ", " + a.Property.City,
                PreferredDate = a.PreferredDate,
                TimeSlot = a.TimeSlot,
                Notes = a.Notes,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<AdminAppointmentDto?> UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status)
    {
        var appointment = await _context.ViewingAppointments
            .Include(a => a.User)
            .Include(a => a.Property)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment is null) return null;

        appointment.Status = status;
        await _context.SaveChangesAsync();

        return new AdminAppointmentDto
        {
            Id = appointment.Id,
            UserId = appointment.UserId,
            ClientName = appointment.User.FullName,
            ClientEmail = appointment.User.Email,
            ClientPhone = appointment.User.PhoneNumber,
            PropertyId = appointment.PropertyId,
            PropertyTitle = appointment.Property.Title,
            PropertyLocation = appointment.Property.Neighborhood + ", " + appointment.Property.City,
            PreferredDate = appointment.PreferredDate,
            TimeSlot = appointment.TimeSlot,
            Notes = appointment.Notes,
            Status = appointment.Status,
            CreatedAt = appointment.CreatedAt
        };
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxFileSizeBytes)
            throw new ArgumentException("Image size must be between 1 byte and 5 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException("Only .jpg, .jpeg, .png, and .webp images are allowed.");

        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var uploadsFolder = Path.Combine(webRoot, "images", "properties");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/properties/{fileName}";
    }

    private void DeleteImageFile(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/images/"))
            return;

        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(webRoot, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private static PropertyResponseDto MapToPropertyDto(Property p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        Description = p.Description,
        Price = p.Price,
        City = p.City,
Neighborhood = p.Neighborhood,
        Area = p.Area,
        Bedrooms = p.Bedrooms,
        Bathrooms = p.Bathrooms,
        ImageUrl = p.ImageUrl,
        Status = p.Status,
        CreatedAt = p.CreatedAt
    };
}