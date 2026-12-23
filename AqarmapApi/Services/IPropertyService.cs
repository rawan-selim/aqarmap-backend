using AqarmapApi.DTOs.Properties;
using AqarmapApi.Enums;

namespace AqarmapApi.Services;

// Contract defining property read operations used by the controller
public interface IPropertyService
{
    Task<PagedResultDto<PropertyListItemDto>> GetPropertiesAsync(
        string? search,
        string? city,
        string? neighborhood,
        decimal? minPrice,
        decimal? maxPrice,
        PropertyStatus? status,
        int? bedrooms,
        int pageNumber = 1,
        int pageSize = 8);

    Task<PropertyDetailsDto?> GetPropertyByIdAsync(int id);
}