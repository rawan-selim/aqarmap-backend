namespace AqarmapApi.Services;

public record PropertyInsight(int PropertyId, string Title, int Favorites,
    int Requests, int Reviews, double AverageRating);

public interface IInsightsService
{
    Task<List<PropertyInsight>> GetTopAsync(string sortBy);
}
