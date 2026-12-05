using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController(
    ITailorService tailorService) : ControllerBase
{
    [HttpGet("tailors/pending")]
    public async Task<IActionResult> GetPendingTailors()
    {
        var tailors = await tailorService
            .GetPendingTailorsAsync();

        return Ok(tailors);
    }

    [HttpPut("tailors/{id:int}/approve")]
    public async Task<IActionResult> ApproveTailor(int id)
    {
        var result = await tailorService
            .ApproveTailorAsync(id);

        if (!result)
        {
            return BadRequest(new
            {
                message = "Tailor not found or approval is not pending."
            });
        }

        return Ok(new
        {
            message = "Tailor approved successfully.",
            approvalStatus = "Approved"
        });
    }
    [HttpPut("tailors/{id:int}/reject")]
    public async Task<IActionResult> RejectTailor(int id)
    {
        var result = await tailorService
            .RejectTailorAsync(id);

        if (!result)
        {
            return BadRequest(new
            {
                message = "Tailor not found or approval is not pending."
            });
        }

        return Ok(new
        {
            message = "Tailor rejected successfully.",
            approvalStatus = "Rejected"
        });
    }

}