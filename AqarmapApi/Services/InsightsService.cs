using AqarmapApi.Data;
using AqarmapApi.Enums;
using Microsoft.EntityFrameworkCore;

namespace AqarmapApi.Services;

public class InsightsService : IInsightsService
{
    private readonly AppDbContext _db;

    public InsightsService(AppDbContext db) => _db = db;

    public Task<List<PropertyInsight>> GetTopAsync(string sortBy)
    {
        var query = _db.Properties.AsNoTracking();

        var sorted = sortBy switch
        {
            "requests" => query.OrderByDescending(p =>
                p.Appointments.Count(a => a.Status != AppointmentStatus.Cancelled)),
            "rating" => query.OrderByDescending(p =>
                p.Reviews.Average(r => (double?)r.Rating) ?? 0),
            _ => query.OrderByDescending(p => p.Favorites.Count)
        };

        return sorted
            .ThenBy(p => p.Id)
            .Take(5)
            .Select(p => new PropertyInsight(
                p.Id,
                p.Title,
                p.Favorites.Count,
                p.Appointments.Count(a => a.Status != AppointmentStatus.Cancelled),
                p.Reviews.Count,
                p.Reviews.Average(r => (double?)r.Rating) ?? 0))
            .ToListAsync();
    }
}
