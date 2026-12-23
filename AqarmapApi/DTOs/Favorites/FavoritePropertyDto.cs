namespace AqarmapApi.DTOs.Favorites;

public class FavoritePropertyDto
{
    public int PropertyId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string City { get; set; } = string.Empty;
public string Neighborhood { get; set; } = string.Empty;
    public double Area { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime AddedAt { get; set; }
}