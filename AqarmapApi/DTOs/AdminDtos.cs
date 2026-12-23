//mem 3 added this file with the code inside it
using System.ComponentModel.DataAnnotations;
using AqarmapApi.Enums;
using Microsoft.AspNetCore.Http;

namespace AqarmapApi.DTOs;

public class CreatePropertyDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

[Required]
public string City { get; set; } = string.Empty;
[Required]
public string Neighborhood { get; set; } = string.Empty;

    [Range(1, double.MaxValue)]
    public double Area { get; set; }

    [Range(0, 50)]
    public int Bedrooms { get; set; }

    [Range(0, 50)]
    public int Bathrooms { get; set; }

    public PropertyStatus Status { get; set; } = PropertyStatus.Available;

    public IFormFile? Image { get; set; }
}

public class UpdatePropertyDto : CreatePropertyDto
{
}

public class UpdatePropertyStatusDto
{
    public PropertyStatus Status { get; set; }
}

public class UpdateAppointmentStatusDto
{
    public AppointmentStatus Status { get; set; }
}

public class PropertyResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string City { get; set; } = string.Empty;
public string Neighborhood { get; set; } = string.Empty;
    public double Area { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public string? ImageUrl { get; set; }
    public PropertyStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminAppointmentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }
    public int PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string PropertyLocation { get; set; } = string.Empty;
  public DateOnly PreferredDate { get; set; }
public string TimeSlot { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminStatsDto
{
    public int TotalProperties { get; set; }
    public int AvailableProperties { get; set; }
    public int RentedProperties { get; set; }
    public int PendingAppointments { get; set; }
    public decimal RentedMonthlyValue { get; set; }
    public decimal TotalPortfolioMonthlyValue { get; set; }
}