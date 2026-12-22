using AqarmapApi.DTOs.Reviews;

namespace AqarmapApi.Services;

// Contract defining review operations used by the controller
public interface IReviewService
{
    Task<List<ReviewResponseDto>> GetPropertyReviewsAsync(int propertyId);
    Task<ReviewResponseDto> AddReviewAsync(int userId, CreateReviewDto dto);
}