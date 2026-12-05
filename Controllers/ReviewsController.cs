using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _service;

    public ReviewsController(IReviewService service)
    {
        _service = service;
    }

    // Submit review
    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<IActionResult> CreateReview(
        CreateReviewDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .CreateReviewAsync(userId, dto);

            return StatusCode(201, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(
                new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                new { message = ex.Message });
        }
    }

    // Get reviews of a tailor
    [AllowAnonymous]
    [HttpGet("tailor/{tailorId:int}")]
    public async Task<IActionResult> GetTailorReviews(
        int tailorId)
    {
        try
        {
            return Ok(await _service
                .GetTailorReviewsAsync(tailorId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(
                new { message = ex.Message });
        }
    }

    // Get rating summary
    [AllowAnonymous]
    [HttpGet("tailor/{tailorId:int}/summary")]
    public async Task<IActionResult> GetReviewSummary(
        int tailorId)
    {
        try
        {
            return Ok(await _service
                .GetReviewSummaryAsync(tailorId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(
                new { message = ex.Message });
        }
    }

    // Get customer's own reviews
    [Authorize(Roles = "Customer")]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyReviews()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        return Ok(await _service
            .GetMyReviewsAsync(userId));
    }
}