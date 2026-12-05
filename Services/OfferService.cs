using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class OfferService(AppDbContext db) : IOfferService
{
    public async Task<OfferResponseDto> CreateOfferAsync(
        string userId, CreateOfferDto dto)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        // 1. Find approved Tailor
        var tailor = await db.tbl_TailorProfile
            .FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (tailor is null)
        {
            throw new UnauthorizedAccessException(
                "Only approved Kotli tailors can submit offers.");
        }

        // 2. Find urgent request
        var request = await db.tbl_UrgentRequest
            .FirstOrDefaultAsync(r =>
                r.Id == dto.UrgentRequestId &&
                r.CustomerId != null &&
                r.CustomerId != "");

        if (request is null)
        {
            throw new KeyNotFoundException(
                "Urgent request not found.");
        }

        // 3. Validate request status and deadline
        if (request.Status != "Open" ||
            request.Deadline < today)
        {
            throw new InvalidOperationException(
                "This request is no longer available.");
        }

        // 4. Validate estimated delivery
        if (dto.EstimatedDelivery is null ||
            dto.EstimatedDelivery.Value < today ||
            dto.EstimatedDelivery.Value > request.Deadline)
        {
            throw new ArgumentException(
                "Estimated delivery must be between today and the request deadline.");
        }

        // 5. Validate price
        if (dto.Price < 1 ||
            dto.Price > 99999999 ||
            decimal.Round(dto.Price, 2) != dto.Price)
        {
            throw new ArgumentException(
                "Invalid offer price.");
        }

        // 6. Check duplicate offer
        var alreadyExists = await db.tbl_Offer
            .AnyAsync(o =>
                o.UrgentRequestId == request.Id &&
                o.TailorProfileId == tailor.Id);

        if (alreadyExists)
        {
            throw new InvalidOperationException(
                "You have already submitted an offer.");
        }

        // 7. Create offer
        var offer = new Offer
        {
            UrgentRequestId = request.Id,
            TailorProfileId = tailor.Id,
            Price = dto.Price,
            EstimatedDelivery = dto.EstimatedDelivery.Value,
            Message = dto.Message?.Trim(),
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        db.tbl_Offer.Add(offer);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx &&
                  (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            throw new InvalidOperationException(
                "You have already submitted an offer.", ex);
        }

        // 8. Return response DTO
        return new OfferResponseDto
        {
            Id = offer.Id,
            UrgentRequestId = offer.UrgentRequestId,
            TailorProfileId = offer.TailorProfileId,
            ShopName = tailor.ShopName,
            Price = offer.Price,
            EstimatedDelivery = offer.EstimatedDelivery,
            Message = offer.Message,
            Status = offer.Status,
            CreatedAt = offer.CreatedAt
        };
    }

    public async Task<List<OfferResponseDto>> GetCustomerOffersAsync(
    string customerId, int requestId)
    {
        // Verify request ownership
        var isOwner = await db.tbl_UrgentRequest
            .AnyAsync(r =>
                r.Id == requestId &&
                r.CustomerId == customerId);

        if (!isOwner)
        {
            throw new KeyNotFoundException(
                "Urgent request not found.");
        }

        // Retrieve offers
        return await db.tbl_Offer
            .AsNoTracking()
            .Where(o =>
                o.UrgentRequestId == requestId &&
                o.UrgentRequest.CustomerId == customerId)
            .OrderBy(o => o.Price)
            .Select(o => new OfferResponseDto
            {
                Id = o.Id,
                UrgentRequestId = o.UrgentRequestId,
                TailorProfileId = o.TailorProfileId,
                ShopName = o.TailorProfile.ShopName,
                Price = o.Price,
                EstimatedDelivery = o.EstimatedDelivery,
                Message = o.Message,
                Status = o.Status,
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();
    }
}