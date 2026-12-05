using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WebTailor.Api.Controllers;

[ApiController]
public class AuthController(
    UserManager<AppUser> userManager,
    AppDbContext db,
    SignInManager<AppUser> signInManager,
    ITailorService tailorService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register/customer")]
    public async Task<IActionResult> RegisterCustomer(
    CustomerRegisterDto dto)
    {
        var existingUser = await userManager
            .FindByNameAsync(dto.PhoneNumber);

        if (existingUser is not null)
        {
            return BadRequest("Phone number already registered.");
        }

        var user = new AppUser
        {
            DisplayName = dto.DisplayName,
            UserName = dto.PhoneNumber,
            PhoneNumber = dto.PhoneNumber
        };

        var result = await userManager.CreateAsync(
            user, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        var roleResult = await userManager.AddToRoleAsync(
            user, "Customer");

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return BadRequest(roleResult.Errors);
        }

        return Ok(new
        {
            message = "Customer registered successfully.",
            user.Id,
            user.DisplayName,
            user.PhoneNumber
        });
    }

    [AllowAnonymous]
    [HttpPost("login/customer")]
    public async Task<IActionResult> LoginCustomer(CustomerLoginDto dto)
    {
        var user = await userManager.FindByNameAsync(dto.PhoneNumber);

        if (user is null || !await userManager.IsInRoleAsync(user, "Customer"))
            return Unauthorized("Invalid phone number or password.");

        var result = await signInManager.PasswordSignInAsync(
            user, dto.Password, isPersistent: false, lockoutOnFailure: true);

        if (!result.Succeeded)
            return Unauthorized("Unable to sign in with these credentials.");

        return Ok(new { message = "Signed in.", role = "Customer" });
    }

    [Authorize(Roles = "Customer")]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await userManager.GetUserAsync(User);

        if (user is null)
            return Unauthorized();

        return Ok(new { user.Id, user.DisplayName, user.PhoneNumber });
    }
    [AllowAnonymous]
    [HttpPost("register/tailor")]
    public async Task<IActionResult> RegisterTailor(
    TailorRegisterDto dto)
    {
        var result = await tailorService.RegisterTailorAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new
        {
            message = "Tailor registered successfully.",
            approvalStatus = "Pending"
        });
    }
    [AllowAnonymous]
    [HttpPost("login/tailor")]
    public async Task<IActionResult> LoginTailor(
    TailorLoginDto dto)
    {
        // Find Tailor account
        var user = await userManager
            .FindByNameAsync(dto.PhoneNumber);

        if (user is null ||
            !await userManager.IsInRoleAsync(user, "Tailor"))
        {
            return Unauthorized("Invalid phone number or password.");
        }

        // Verify password without creating a session
        var result = await signInManager.CheckPasswordSignInAsync(
            user, dto.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized("Unable to sign in with these credentials.");
        }

        // Get Tailor shop profile
        var profile = await db.tbl_TailorProfile
            .FirstOrDefaultAsync(t => t.UserId == user.Id);

        if (profile is null)
        {
            return NotFound("Tailor profile not found.");
        }

        // Check Admin approval
        if (profile.ApprovalStatus != "Approved")
        {
            return StatusCode(403, new
            {
                message = "Shop approval is required.",
                approvalStatus = profile.ApprovalStatus
            });
        }

        // Create authenticated session
        await signInManager.SignInAsync(
            user, isPersistent: false);

        return Ok(new
        {
            message = "Signed in successfully.",
            role = "Tailor",
            shopName = profile.ShopName,
            approvalStatus = profile.ApprovalStatus
        });
    }

    [AllowAnonymous]
    [HttpPost("login/admin")]
    public async Task<IActionResult> LoginAdmin(
    AdminLoginDto dto)
    {
        var user = await userManager
            .FindByNameAsync(dto.Username);

        if (user is null ||
            !await userManager.IsInRoleAsync(user, "Admin"))
        {
            return Unauthorized("Invalid username or password.");
        }

        var result = await signInManager.PasswordSignInAsync(
            user,
            dto.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return Unauthorized("Unable to sign in.");
        }

        return Ok(new
        {
            message = "Admin signed in successfully.",
            role = "Admin"
        });
    }
}
