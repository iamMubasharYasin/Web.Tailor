using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;

    public ReviewService(AppDbContext db)
    {
        _db = db;
    }

    // Submit review
    public async Task<ReviewResponseDto> CreateReviewAsync(
        string userId,
        CreateReviewDto dto)
    {
        var order = await _db.Set<Order>()
            .FirstOrDefaultAsync(o =>
                o.Id == dto.OrderId &&
                o.CustomerId == userId &&
                o.OrderType == "Marketplace");

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Marketplace order not found.");
        }

        if (order.Status != "Delivered")
        {
            throw new ArgumentException(
                "Only delivered orders can be reviewed.");
        }

        if (dto.Rating < 1 || dto.Rating > 5)
        {
            throw new ArgumentException(
                "Rating must be between 1 and 5.");
        }

        var alreadyReviewed = await _db.Set<Review>()
            .AnyAsync(r => r.OrderId == order.Id);

        if (alreadyReviewed)
        {
            throw new ArgumentException(
                "This order has already been reviewed.");
        }

        var review = new Review
        {
            OrderId = order.Id,
            CustomerId = userId,
            TailorProfileId = order.TailorProfileId,
            Rating = dto.Rating,
            Comment = dto.Comment?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Set<Review>().Add(review);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx &&
                  (sqlEx.Number == 2601 ||
                   sqlEx.Number == 2627))
        {
            throw new ArgumentException(
                "This order has already been reviewed.");
        }

        return await _db.Set<Review>()
            .AsNoTracking()
            .Where(r => r.Id == review.Id)
            .Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                OrderId = r.OrderId,
                TailorProfileId = r.TailorProfileId,
                CustomerName = r.Customer.DisplayName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .FirstAsync();
    }

    // Verify publicly available tailor
    private async Task VerifyTailorAsync(int tailorId)
    {
        var exists = await _db.Set<TailorProfile>()
            .AnyAsync(t =>
                t.Id == tailorId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (!exists)
        {
            throw new KeyNotFoundException(
                "Approved tailor not found.");
        }
    }

    // Get tailor reviews
    public async Task<List<ReviewResponseDto>>
        GetTailorReviewsAsync(int tailorId)
    {
        await VerifyTailorAsync(tailorId);

        return await _db.Set<Review>()
            .AsNoTracking()
            .Where(r => r.TailorProfileId == tailorId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                OrderId = r.OrderId,
                TailorProfileId = r.TailorProfileId,
                CustomerName = r.Customer.DisplayName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }

    // Calculate rating summary
    public async Task<ReviewSummaryDto>
        GetReviewSummaryAsync(int tailorId)
    {
        await VerifyTailorAsync(tailorId);

        var ratings = await _db.Set<Review>()
            .AsNoTracking()
            .Where(r => r.TailorProfileId == tailorId)
            .Select(r => r.Rating)
            .ToListAsync();

        return new ReviewSummaryDto
        {
            TailorProfileId = tailorId,
            TotalReviews = ratings.Count,

            AverageRating = ratings.Count == 0
                ? 0
                : Math.Round(ratings.Average(), 2),

            FiveStars = ratings.Count(r => r == 5),
            FourStars = ratings.Count(r => r == 4),
            ThreeStars = ratings.Count(r => r == 3),
            TwoStars = ratings.Count(r => r == 2),
            OneStar = ratings.Count(r => r == 1)
        };
    }

    // Get customer's submitted reviews
    public async Task<List<ReviewResponseDto>>
        GetMyReviewsAsync(string userId)
    {
        return await _db.Set<Review>()
            .AsNoTracking()
            .Where(r => r.CustomerId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                OrderId = r.OrderId,
                TailorProfileId = r.TailorProfileId,
                CustomerName = r.Customer.DisplayName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();
    }
}