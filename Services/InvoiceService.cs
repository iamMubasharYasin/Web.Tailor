using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _db;

    public InvoiceService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<InvoiceResponseDto>
        GetInvoiceAsync(
            string userId,
            int orderId)
    {
        // Verify approved tailor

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

        // Retrieve tailor's order

        var order = await _db.tbl_Order
            .AsNoTracking()
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                o.TailorProfileId == tailor.Id);

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Order not found.");
        }

        if (order.Status == "Cancelled")
        {
            throw new ArgumentException(
                "Invoice unavailable for cancelled order.");
        }

        if (order.Status == "Details Pending")
        {
            throw new ArgumentException(
                "Order details must be completed first.");
        }

        // Retrieve order garments

        var items = await _db.tbl_OrderGarment
            .AsNoTracking()
            .Where(g => g.OrderId == order.Id)
            .OrderBy(g => g.Id)
            .Select(g => new InvoiceItemDto
            {
                GarmentId = g.Id,
                GarmentType = g.GarmentType,
                StitchingCharges = g.StitchingCharges,
                Instructions = g.Instructions,
                Status = g.Status
            })
            .ToListAsync();

        if (items.Count == 0)
        {
            throw new ArgumentException(
                "Order does not contain garments.");
        }

        // Calculate payment status

        var remainingAmount =
            order.TotalAmount - order.AdvanceAmount;

        string paymentStatus;

        if (remainingAmount <= 0)
        {
            paymentStatus = "Paid";
        }
        else if (order.AdvanceAmount > 0)
        {
            paymentStatus = "Partially Paid";
        }
        else
        {
            paymentStatus = "Unpaid";
        }

        // Generate invoice response

        return new InvoiceResponseDto
        {
            InvoiceNumber = $"INV-{order.Id:D6}",

            OrderId = order.Id,

            TailorProfileId = tailor.Id,

            CustomerName =
                order.CustomerName ??
                order.Customer?.DisplayName,

            CustomerPhoneNumber =
                order.CustomerPhoneNumber ??
                order.Customer?.PhoneNumber,

            OrderType = order.OrderType,

            OrderStatus = order.Status,

            OrderDate = order.CreatedAt,

            DeliveryDate = order.DeliveryDate,

            GeneratedAt = DateTime.UtcNow,

            TotalAmount = order.TotalAmount,

            AmountReceived = order.AdvanceAmount,

            RemainingAmount = remainingAmount,

            PaymentStatus = paymentStatus,

            Items = items
        };
    }
}