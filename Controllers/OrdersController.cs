
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(
    IOrderService orderService) : ControllerBase
{
    // Accept offer and create marketplace order
    [Authorize(Roles = "Customer")]
    [HttpPost("accept-offer")]
    public async Task<IActionResult> AcceptOffer(
        AcceptOfferDto dto)
    {
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        try
        {
            var order = await orderService
                .AcceptOfferAsync(customerId, dto);

            return StatusCode(
                StatusCodes.Status201Created, order);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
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

    // Get logged-in customer's orders
    [Authorize(Roles = "Customer")]
    [HttpGet("customer/mine")]
    public async Task<IActionResult> GetMyOrders()
    {
        var customerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Unauthorized();
        }

        var orders = await orderService
            .GetCustomerOrdersAsync(customerId);

        return Ok(orders);
    }

    // Get approved tailor's own orders
    [Authorize(Roles = "Tailor")]
    [HttpGet("tailor/mine")]
    public async Task<IActionResult> GetTailorOrders()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        try
        {
            var orders = await orderService
                .GetTailorOrdersAsync(userId);

            return Ok(orders);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = ex.Message
                });
        }
    }
}
