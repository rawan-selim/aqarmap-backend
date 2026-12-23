using System.Security.Claims;
using AqarmapApi.DTOs.Reviews;
using AqarmapApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AqarmapApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    // Public: get all reviews for a specific property
    [HttpGet("property/{propertyId:int}")]
    public async Task<IActionResult> GetByProperty(int propertyId)
    {
        var reviews = await _reviewService.GetPropertyReviewsAsync(propertyId);
        return Ok(reviews);
    }

    // Logged-in users only: add a new review linked to their user ID
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
    {
        try
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
            var created = await _reviewService.AddReviewAsync(int.Parse(userIdClaim!), dto);
            return Ok(created);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}