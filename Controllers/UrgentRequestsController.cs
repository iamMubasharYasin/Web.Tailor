
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/urgent-requests")]
public class UrgentRequestsController : ControllerBase
{
    private readonly AppDbContext _db;

    public UrgentRequestsController(AppDbContext db)
    {
        _db = db;
    }

    // Create urgent request
    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUrgentRequestDto dto, CancellationToken ct)
    {
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(customerId))
            return Unauthorized();

        if (dto.Deadline < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Deadline must be today or later.");

        var request = new UrgentRequest
        {
            GarmentType = dto.GarmentType.Trim(),
            Deadline = dto.Deadline,
            Budget = dto.Budget,
            Instructions = dto.Instructions?.Trim(),
            Status = "Open",
            CustomerId = customerId
        };

        _db.tbl_UrgentRequest.Add(request);

        await _db.SaveChangesAsync(ct);

        return StatusCode(StatusCodes.Status201Created, request);
    }

    // Get current customer's requests
    [Authorize(Roles = "Customer")]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMyRequests()
    {
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(customerId))
        {
            return Unauthorized();
        }

        var requests = await _db.tbl_UrgentRequest
            .Where(r => r.CustomerId == customerId)
            .ToListAsync();

        return Ok(requests);
    }

    // Get marketplace requests for approved tailors
    [Authorize(Roles = "Tailor")]
    [HttpGet("open")]
    public async Task<IActionResult> GetOpenRequests()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        // Verify approved Kotli Tailor
        var isApproved = await _db.tbl_TailorProfile
            .AnyAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (!isApproved)
        {
            return StatusCode(403, new
            {
                message = "Only approved Kotli tailors can access marketplace."
            });
        }

        // Convert current date to DateOnly
        var today = DateOnly.FromDateTime(DateTime.Today);

        // Retrieve open and unexpired requests
        var requests = await _db.tbl_UrgentRequest
            .AsNoTracking()
            .Where(r =>
    r.Status == "Open" &&
    r.Deadline >= today &&
    r.CustomerId != null &&
    r.CustomerId != "")

            .Select(r => new MarketplaceRequestDto
            {
                Id = r.Id,
                GarmentType = r.GarmentType,
                Deadline = r.Deadline,
                Budget = r.Budget,
                Instructions = r.Instructions,
                Status = r.Status
            })
            .ToListAsync();

        return Ok(requests);
    }
}
