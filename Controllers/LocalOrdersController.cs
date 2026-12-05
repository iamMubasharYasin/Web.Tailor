using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/local-orders")]
[Authorize(Roles = "Tailor")]
public class LocalOrdersController : ControllerBase
{
    private readonly ILocalOrderService _service;

    public LocalOrdersController(
        ILocalOrderService service)
    {
        _service = service;
    }

    // Create local order
    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        CreateLocalOrderDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .CreateOrderAsync(userId, dto);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = result.Id },
                result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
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

    // Get all local orders
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetOrdersAsync(userId);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
        }
    }

    // Get order by ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetOrderByIdAsync(userId, id);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(
                new { message = ex.Message });
        }
    }

    // Receive payment
    [HttpPatch("{id:int}/payment")]
    public async Task<IActionResult> UpdatePayment(
        int id,
        UpdateOrderPaymentDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            return Ok(await _service
                .UpdatePaymentAsync(userId, id, dto));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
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

    // Update individual garment status
    [HttpPatch("{id:int}/garments/{garmentId:int}/status")]
    public async Task<IActionResult> UpdateGarmentStatus(
        int id,
        int garmentId,
        UpdateGarmentStatusDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            return Ok(await _service
                .UpdateGarmentStatusAsync(
                    userId, id, garmentId, dto));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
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

    // Cancel local order
    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            return Ok(await _service
                .CancelOrderAsync(userId, id));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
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

    // Search local customers
    [HttpGet("customers/search")]
    public async Task<IActionResult> SearchCustomers(
        [FromQuery] string search = "")
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .SearchCustomersAsync(userId, search);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
        }
    }

    // Get customer order history
    [HttpGet("customers/history")]
    public async Task<IActionResult> GetCustomerHistory(
        [FromQuery] string phoneNumber)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .GetCustomerHistoryAsync(
                    userId, phoneNumber);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                new { message = ex.Message });
        }
    }

    // Complete marketplace order details
    [HttpPost("marketplace/{id:int}/complete-details")]
    public async Task<IActionResult> CompleteMarketplaceOrder(
        int id,
        CompleteMarketplaceOrderDto dto)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var result = await _service
                .CompleteMarketplaceOrderAsync(
                    userId, id, dto);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403,
                new { message = ex.Message });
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
}