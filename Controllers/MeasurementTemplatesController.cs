using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/measurement-templates")]
[Authorize(Roles = "Tailor")]
public class MeasurementTemplatesController : ControllerBase
{
    private readonly IMeasurementTemplateService _service;

    public MeasurementTemplatesController(
        IMeasurementTemplateService service)
    {
        _service = service;
    }

    // Create custom measurement template
    [HttpPost]
    public async Task<IActionResult> CreateTemplate(
        CreateMeasurementTemplateDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .CreateTemplateAsync(userId, dto);

            return CreatedAtAction(
                nameof(GetTemplateById),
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
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // Get all available templates
    [HttpGet]
    public async Task<IActionResult> GetTemplates()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetTemplatesAsync(userId);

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

    // Get template by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTemplateById(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetTemplateByIdAsync(userId, id);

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

    // Update custom template
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTemplate(
        int id,
        CreateMeasurementTemplateDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .UpdateTemplateAsync(userId, id, dto);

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

    // Deactivate custom template
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateTemplate(
        int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            await _service
                .DeactivateTemplateAsync(userId, id);

            return Ok(new
            {
                message = "Template deactivated successfully."
            });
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
}