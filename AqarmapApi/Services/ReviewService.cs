using AqarmapApi.Data;
using AqarmapApi.DTOs.Reviews;
using AqarmapApi.Enums;
using AqarmapApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AqarmapApi.Services;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _context;

    public ReviewService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReviewResponseDto>> GetPropertyReviewsAsync(int propertyId)
    {
        return await _context.Reviews
            .AsNoTracking()
            .Where(r => r.PropertyId == propertyId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                PropertyId = r.PropertyId,
                ReviewerName = r.User != null ? r.User.FullName : "Client",
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ReviewResponseDto> AddReviewAsync(int userId, CreateReviewDto dto)
    {
        var propertyExists = await _context.Properties.AnyAsync(p => p.Id == dto.PropertyId);
        if (!propertyExists)
            throw new KeyNotFoundException("Property not found.");

        var hasConfirmedViewing = await _context.ViewingAppointments.AnyAsync(a =>
            a.UserId == userId &&
            a.PropertyId == dto.PropertyId &&
            a.Status == AppointmentStatus.Confirmed);
        if (!hasConfirmedViewing)
            throw new InvalidOperationException("You can review only after a confirmed viewing appointment.");

        var review = new Review
        {
            PropertyId = dto.PropertyId,
            UserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var reviewerName = await _context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.FullName)
            .FirstOrDefaultAsync() ?? "Client";

        return new ReviewResponseDto
        {
            Id = review.Id,
            PropertyId = review.PropertyId,
            ReviewerName = reviewerName,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }
}
