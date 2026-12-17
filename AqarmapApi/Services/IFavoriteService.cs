using AqarmapApi.DTOs.Favorites;

namespace AqarmapApi.Services;

public interface IFavoriteService
{
    Task<IEnumerable<FavoritePropertyDto>> GetUserFavoritesAsync(int userId);
    Task<bool> AddFavoriteAsync(int userId, int propertyId);
    Task<bool> RemoveFavoriteAsync(int userId, int propertyId);
}