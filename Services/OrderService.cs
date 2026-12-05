using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class OrderService(AppDbContext db) : IOrderService
{
    public async Task<OrderResponseDto> AcceptOfferAsync(
        string customerId,
        AcceptOfferDto dto)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        // 1. Start database transaction
        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            // 2. Find offer and verify customer ownership
            var offer = await db.tbl_Offer
                .Include(o => o.UrgentRequest)
                .Include(o => o.TailorProfile)
                .FirstOrDefaultAsync(o =>
                    o.Id == dto.OfferId &&
                    o.UrgentRequest.CustomerId == customerId);

            if (offer is null)
            {
                throw new KeyNotFoundException(
                    "Offer not found.");
            }

            var request = offer.UrgentRequest;

            // 3. Validate urgent request
            if (request.Status != "Open" ||
                request.Deadline < today)
            {
                throw new InvalidOperationException(
                    "This request is no longer available.");
            }

            // 4. Validate offer
            if (offer.Status != "Pending")
            {
                throw new InvalidOperationException(
                    "This offer is no longer available.");
            }

            if (offer.EstimatedDelivery < today ||
                offer.EstimatedDelivery > request.Deadline)
            {
                throw new InvalidOperationException(
                    "Offer delivery date is no longer valid.");
            }

            // 5. Verify Tailor approval
            if (offer.TailorProfile.ApprovalStatus != "Approved" ||
                offer.TailorProfile.City != "Kotli")
            {
                throw new InvalidOperationException(
                    "Tailor is not available.");
            }

            // 6. Prevent duplicate orders
            var orderExists = await db.tbl_Order
                .AnyAsync(o =>
                    o.UrgentRequestId == request.Id ||
                    o.OfferId == offer.Id);

            if (orderExists)
            {
                throw new InvalidOperationException(
                    "An order already exists for this request.");
            }

            // 7. Get customer information
            var customer = await db.Users
                .FirstOrDefaultAsync(u => u.Id == customerId);

            if (customer is null)
            {
                throw new KeyNotFoundException(
                    "Customer not found.");
            }

            // 8. Accept selected offer
            offer.Status = "Accepted";

            // 9. Reject other pending offers
            await db.tbl_Offer
                .Where(o =>
                    o.UrgentRequestId == request.Id &&
                    o.Id != offer.Id &&
                    o.Status == "Pending")
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        o => o.Status, "Rejected"));

            // 10. Close urgent request
            request.Status = "Closed";

            // 11. Create new order
            var order = new Order
            {
                UrgentRequestId = request.Id,
                OfferId = offer.Id,
                CustomerId = customerId,
                TailorProfileId = offer.TailorProfileId,

                OrderType = "Marketplace",

                TotalAmount = offer.Price,
                AdvanceAmount = 0,

                DeliveryDate = offer.EstimatedDelivery,

                Status = "Details Pending",
                CreatedAt = DateTime.UtcNow
            };

            db.tbl_Order.Add(order);

            // 12. Save all changes
            await db.SaveChangesAsync();

            // 13. Commit transaction
            await transaction.CommitAsync();

            // 14. Return order details
            return new OrderResponseDto
            {
                Id = order.Id,
                UrgentRequestId = order.UrgentRequestId,
                OfferId = order.OfferId,

                CustomerName = customer.DisplayName,

                TailorProfileId = order.TailorProfileId,
                ShopName = offer.TailorProfile.ShopName,

                GarmentType = request.GarmentType,
                OrderType = order.OrderType,

                TotalAmount = order.TotalAmount,
                AdvanceAmount = order.AdvanceAmount,
                RemainingAmount = order.RemainingAmount,

                DeliveryDate = order.DeliveryDate,
                Status = order.Status,

                CreatedAt = order.CreatedAt,
                ConfirmedAt = order.ConfirmedAt,
                DeliveredAt = order.DeliveredAt
            };
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx &&
                  (sqlEx.Number == 2601 ||
                   sqlEx.Number == 2627))
        {
            await transaction.RollbackAsync();

            throw new InvalidOperationException(
                "An order already exists for this request.", ex);
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            throw new InvalidOperationException(
                "Another operation is in progress. Please try again.", ex);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx &&
                  sqlEx.Number == 1205)
        {
            throw new InvalidOperationException(
                "Another operation is in progress. Please try again.", ex);
        }
    }
    public async Task<List<OrderResponseDto>> GetCustomerOrdersAsync(
    string customerId)
    {
        return await db.tbl_Order
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderResponseDto
            {
                Id = o.Id,
                UrgentRequestId = o.UrgentRequestId,
                OfferId = o.OfferId,

                CustomerName = o.Customer != null
                    ? o.Customer.DisplayName : null,

                TailorProfileId = o.TailorProfileId,
                ShopName = o.TailorProfile.ShopName,

                GarmentType = o.UrgentRequest != null
                    ? o.UrgentRequest.GarmentType : null,

                OrderType = o.OrderType,
                TotalAmount = o.TotalAmount,
                AdvanceAmount = o.AdvanceAmount,
                RemainingAmount = o.TotalAmount - o.AdvanceAmount,

                DeliveryDate = o.DeliveryDate,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                ConfirmedAt = o.ConfirmedAt,
                DeliveredAt = o.DeliveredAt
            })
            .ToListAsync();
    }


    public async Task<List<OrderResponseDto>> GetTailorOrdersAsync(
    string userId)
    {
        // Verify approved Tailor
        var tailor = await db.tbl_TailorProfile
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (tailor is null)
        {
            throw new UnauthorizedAccessException(
                "Only approved Kotli tailors can access orders.");
        }

        // Retrieve Tailor's own orders
        return await db.tbl_Order
            .AsNoTracking()
            .Where(o => o.TailorProfileId == tailor.Id)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderResponseDto
            {
                Id = o.Id,
                UrgentRequestId = o.UrgentRequestId,
                OfferId = o.OfferId,

                CustomerName = o.Customer != null
                    ? o.Customer.DisplayName : null,

                TailorProfileId = o.TailorProfileId,
                ShopName = o.TailorProfile.ShopName,

                GarmentType = o.UrgentRequest != null
                    ? o.UrgentRequest.GarmentType : null,

                OrderType = o.OrderType,
                TotalAmount = o.TotalAmount,
                AdvanceAmount = o.AdvanceAmount,
                RemainingAmount = o.TotalAmount - o.AdvanceAmount,

                DeliveryDate = o.DeliveryDate,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                ConfirmedAt = o.ConfirmedAt,
                DeliveredAt = o.DeliveredAt
            })
            .ToListAsync();
    }


}