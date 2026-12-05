using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class TailorDashboardService
    : ITailorDashboardService
{
    private readonly AppDbContext _db;

    public TailorDashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TailorDashboardResponseDto>
        GetDashboardAsync(string userId)
    {
        var tailor = await _db.tbl_TailorProfile
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (tailor == null)
        {
            throw new UnauthorizedAccessException(
                "Approved tailor account required.");
        }

        // Get tailor's orders
        var orders = await _db.tbl_Order
            .AsNoTracking()
            .Where(o => o.TailorProfileId == tailor.Id)
            .ToListAsync();

        // Exclude cancelled orders from financial totals
        var activeOrders = orders
            .Where(o => o.Status != "Cancelled")
            .ToList();

        // Count garments
        var totalGarments = await _db.tbl_OrderGarment
            .CountAsync(g =>
                g.Order.TailorProfileId == tailor.Id &&
                g.Order.Status != "Cancelled");

        // Count distinct customers
        var totalCustomers = orders
            .Select(o =>
                !string.IsNullOrWhiteSpace(o.CustomerId)
                    ? "User:" + o.CustomerId
                    : !string.IsNullOrWhiteSpace(
                        o.CustomerPhoneNumber)
                        ? "Phone:" + o.CustomerPhoneNumber
                        : null)
            .Where(key => key != null)
            .Distinct()
            .Count();

        // Get tailor reviews
        var ratings = await _db.tbl_Review
            .AsNoTracking()
            .Where(r => r.TailorProfileId == tailor.Id)
            .Select(r => r.Rating)
            .ToListAsync();

        return new TailorDashboardResponseDto
        {
            TotalOrders = orders.Count,

            LocalOrders = orders.Count(o =>
                o.OrderType == "Local"),

            MarketplaceOrders = orders.Count(o =>
                o.OrderType == "Marketplace"),

            PendingOrders = orders.Count(o =>
                o.Status == "Pending" ||
                o.Status == "Details Pending" ||
                o.Status == "Confirmed"),

            InProgressOrders = orders.Count(o =>
                o.Status == "In Progress"),

            PartiallyReadyOrders = orders.Count(o =>
                o.Status == "Partially Ready"),

            ReadyOrders = orders.Count(o =>
                o.Status == "Ready"),

            DeliveredOrders = orders.Count(o =>
                o.Status == "Delivered"),

            CancelledOrders = orders.Count(o =>
                o.Status == "Cancelled"),

            TotalCustomers = totalCustomers,

            TotalGarments = totalGarments,

            TotalRevenue = activeOrders.Sum(o =>
                o.TotalAmount),

            TotalReceived = activeOrders.Sum(o =>
                o.AdvanceAmount),

            RemainingAmount = activeOrders.Sum(o =>
                o.TotalAmount - o.AdvanceAmount),

            TotalReviews = ratings.Count,

            AverageRating = ratings.Count == 0
                ? 0
                : Math.Round(ratings.Average(), 2)
        };
    }
}