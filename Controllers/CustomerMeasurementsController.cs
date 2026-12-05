using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.Tailor.Services.Interfaces;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/customer-measurements")]
[Authorize(Roles = "Tailor")]
public class CustomerMeasurementsController : ControllerBase
{
    private readonly ICustomerMeasurementService _service;

    public CustomerMeasurementsController(
        ICustomerMeasurementService service)
    {
        _service = service;
    }

    // Create measurement profile
    [HttpPost]
    public async Task<IActionResult> CreateProfile(
        SaveCustomerMeasurementProfileDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .CreateProfileAsync(userId, dto);

            return CreatedAtAction(
                nameof(GetProfileById),
                new { id = result.Id },
                result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new
            {
                message = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // Get all customer measurement profiles
    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetCustomerProfiles(
        string customerId)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetCustomerProfilesAsync(
                    userId, customerId);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new
            {
                message = ex.Message
            });
        }
    }

    // Get profile by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProfileById(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetProfileByIdAsync(userId, id);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new
            {
                message = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }

    // Update measurement profile
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProfile(
        int id,
        SaveCustomerMeasurementProfileDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .UpdateProfileAsync(userId, id, dto);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new
            {
                message = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}