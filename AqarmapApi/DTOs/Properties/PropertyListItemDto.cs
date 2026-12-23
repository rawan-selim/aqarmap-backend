using AqarmapApi.Enums;

namespace AqarmapApi.DTOs.Properties;

// Summary property data used for listing cards on the frontend
public class PropertyListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public PropertyStatus Status { get; set; }
    public string? ImageUrl { get; set; }
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
}