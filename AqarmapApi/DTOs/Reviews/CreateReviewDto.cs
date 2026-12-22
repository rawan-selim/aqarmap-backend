using System.ComponentModel.DataAnnotations;

namespace AqarmapApi.DTOs.Reviews;

// Data sent from the frontend when adding a new review
public class CreateReviewDto
{
    [Required]
    public int PropertyId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Comment { get; set; } = string.Empty;
}