using AqarmapApi.DTOs.Reviews;
using AqarmapApi.Enums;

namespace AqarmapApi.DTOs.Properties;

// Full property details returned when viewing a single property (inherits basic info)
public class PropertyDetailsDto : PropertyListItemDto
{
    public string Description { get; set; } = string.Empty;
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public double Area { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ReviewResponseDto> Reviews { get; set; } = new();
}