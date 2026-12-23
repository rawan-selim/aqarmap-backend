using AqarmapApi.Data;
using AqarmapApi.DTOs.Favorites;
using AqarmapApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AqarmapApi.Services;

public class FavoriteService : IFavoriteService
{
    private readonly AppDbContext _context;

    public FavoriteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FavoritePropertyDto>> GetUserFavoritesAsync(int userId)
    {
        return await _context.Favorites
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .Include(f => f.Property)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new FavoritePropertyDto
            {
                PropertyId = f.PropertyId,
                Title = f.Property.Title,
                Price = f.Property.Price,
                City = f.Property.City,
Neighborhood = f.Property.Neighborhood,
                Area = f.Property.Area,
                Bedrooms = f.Property.Bedrooms,
                Bathrooms = f.Property.Bathrooms,
                Status = f.Property.Status.ToString(),
                ImageUrl = f.Property.ImageUrl,
                AddedAt = f.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<bool> AddFavoriteAsync(int userId, int propertyId)
    {
        var propertyExists = await _context.Properties.AnyAsync(p => p.Id == propertyId);
        if (!propertyExists)
        {
            throw new KeyNotFoundException("Property not found.");
        }

        var alreadyExists = await _context.Favorites
            .AnyAsync(f => f.UserId == userId && f.PropertyId == propertyId);
        if (alreadyExists)
        {
            return false;
        }

        var favorite = new Favorite
        {
            UserId = userId,
            PropertyId = propertyId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveFavoriteAsync(int userId, int propertyId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.PropertyId == propertyId);

        if (favorite is null)
        {
            return false;
        }

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
        return true;
    }
}