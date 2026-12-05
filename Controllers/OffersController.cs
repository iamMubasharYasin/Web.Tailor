using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/offers")]
public class OffersController(
    IOfferService offerService) : ControllerBase
{
    [Authorize(Roles = "Tailor")]
    [HttpPost]
    public async Task<IActionResult> CreateOffer(
        CreateOfferDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var offer = await offerService
                .CreateOfferAsync(userId, dto);

            return StatusCode(
                StatusCodes.Status201Created, offer);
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
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    [Authorize(Roles = "Customer")]
    [HttpGet("request/{requestId:int}")]
    public async Task<IActionResult> GetCustomerOffers(
    int requestId)
    {
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        try
        {
            var offers = await offerService
                .GetCustomerOffersAsync(customerId, requestId);

            return Ok(offers);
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