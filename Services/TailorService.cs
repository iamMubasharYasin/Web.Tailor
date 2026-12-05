using Microsoft.AspNetCore.Identity;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WebTailor.Api.Services;

public class TailorService(
    UserManager<AppUser> userManager,
    AppDbContext db) : ITailorService
{
    public async Task<IdentityResult> RegisterTailorAsync(
        TailorRegisterDto dto)
    {
        // Check duplicate phone number
        var existingUser = await userManager
            .FindByNameAsync(dto.PhoneNumber);

        if (existingUser is not null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "DuplicatePhoneNumber",
                    Description = "Phone number already registered."
                });
        }

        // Start transaction
        await using var transaction =
            await db.Database.BeginTransactionAsync();

        // Create user account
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
            await transaction.RollbackAsync();
            return result;
        }

        // Assign Tailor role
        var roleResult = await userManager.AddToRoleAsync(
            user, "Tailor");

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();
            return roleResult;
        }

        // Create shop profile
        var profile = new TailorProfile
        {
            UserId = user.Id,
            ShopName = dto.ShopName,
            ShopAddress = dto.ShopAddress,
            OpeningHours = dto.OpeningHours,
            GoogleMapsUrl = dto.GoogleMapsUrl,
            City = "Kotli",
            ApprovalStatus = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        db.tbl_TailorProfile.Add(profile);

        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return IdentityResult.Success;
    }

    public async Task<List<PendingTailorDto>> GetPendingTailorsAsync()
    {
        return await db.tbl_TailorProfile
            .AsNoTracking()
            .Where(t => t.ApprovalStatus == "Pending")
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new PendingTailorDto
            {
                Id = t.Id,
                DisplayName = t.User.DisplayName,
                PhoneNumber = t.User.PhoneNumber ?? string.Empty,
                ShopName = t.ShopName,
                ShopAddress = t.ShopAddress,
                City = t.City,
                ApprovalStatus = t.ApprovalStatus,
                CreatedAt = t.CreatedAt
            }).ToListAsync();
    }

    public async Task<bool> ApproveTailorAsync(int id)
    {
        var tailor = await db.tbl_TailorProfile
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.ApprovalStatus == "Pending");

        if (tailor is null)
        {
            return false;
        }

        tailor.ApprovalStatus = "Approved";

        await db.SaveChangesAsync();

        return true;
    }
    public async Task<bool> RejectTailorAsync(int id)
    {
        var affectedRows = await db.tbl_TailorProfile
            .Where(t => t.Id == id &&
                        t.ApprovalStatus == "Pending")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    t => t.ApprovalStatus,
                    "Rejected"));

        return affectedRows > 0;
    }

}
