namespace AqarmapApi.DTOs.Reviews;

// Shape of review data returned to the frontend
public class ReviewResponseDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}