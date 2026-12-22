using AqarmapApi.Data;
using AqarmapApi.DTOs.Properties;
using AqarmapApi.DTOs.Reviews;
using AqarmapApi.Enums;
using Microsoft.EntityFrameworkCore;

namespace AqarmapApi.Services;

public class PropertyService : IPropertyService
{
    private readonly AppDbContext _context;

    public PropertyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<PropertyListItemDto>> GetPropertiesAsync(
        string? search,
        string? location,
        decimal? minPrice,
        decimal? maxPrice,
        PropertyStatus? status,
        int? bedrooms,
        int pageNumber = 1,
        int pageSize = 9)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize is < 1 or > 50 ? 9 : pageSize;

        var query = _context.Properties.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(term) ||
                p.Location.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var locTerm = location.Trim().ToLower();
            query = query.Where(p => p.Location.ToLower().Contains(locTerm));
        }

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);
if (bedrooms.HasValue)
    query = query.Where(p => p.Bedrooms == bedrooms.Value);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PropertyListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Location = p.Location,
                Price = p.Price,
                Status = p.Status,
                ImageUrl = p.ImageUrl,
                ReviewsCount = p.Reviews.Count,
                AverageRating = p.Reviews.Any() ? Math.Round(p.Reviews.Average(r => r.Rating), 1) : 0
            })
            .ToListAsync();

        return new PagedResultDto<PropertyListItemDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PropertyDetailsDto?> GetPropertyByIdAsync(int id)
    {
        return await _context.Properties
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PropertyDetailsDto
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Location = p.Location,
                Price = p.Price,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                Area = p.Area,
                Status = p.Status,
                ImageUrl = p.ImageUrl,
                CreatedAt = p.CreatedAt,
                ReviewsCount = p.Reviews.Count,
                AverageRating = p.Reviews.Any() ? Math.Round(p.Reviews.Average(r => r.Rating), 1) : 0,
                Reviews = p.Reviews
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
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }
}
