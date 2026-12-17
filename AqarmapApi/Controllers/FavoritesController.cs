using System.Security.Claims;
using AqarmapApi.DTOs.Favorites;
using AqarmapApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AqarmapApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FavoritePropertyDto>>> GetMyFavorites()
    {
        var userId = GetCurrentUserId();
        var favorites = await _favoriteService.GetUserFavoritesAsync(userId);
        return Ok(favorites);
    }

    [HttpPost("{propertyId:int}")]
    public async Task<IActionResult> AddToFavorites([FromRoute] int propertyId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var added = await _favoriteService.AddFavoriteAsync(userId, propertyId);

            if (!added)
            {
                return Conflict(new { message = "Property is already in your favorites." });
            }

            return StatusCode(StatusCodes.Status201Created, new { message = "Property added to favorites." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{propertyId:int}")]
    public async Task<IActionResult> RemoveFromFavorites([FromRoute] int propertyId)
    {
        var userId = GetCurrentUserId();
        var removed = await _favoriteService.RemoveFavoriteAsync(userId, propertyId);

        if (!removed)
        {
            return NotFound(new { message = "Property not found in your favorites." });
        }

        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user token.");
        }

        return userId;
    }
}