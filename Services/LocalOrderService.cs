using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class LocalOrderService : ILocalOrderService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public LocalOrderService(
        AppDbContext db,
        UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // ==========================================
    // VERIFY APPROVED TAILOR
    // ==========================================

    private async Task<TailorProfile> GetTailorAsync(
        string userId)
    {
        var tailor = await _db.tbl_TailorProfile
            .FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (tailor == null)
        {
            throw new UnauthorizedAccessException(
                "Approved tailor account required.");
        }

        return tailor;
    }

    // ==========================================
    // CREATE LOCAL ORDER
    // ==========================================

    public async Task<LocalOrderResponseDto>
        CreateOrderAsync(
            string userId,
            CreateLocalOrderDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        if (dto.DeliveryDate <
            DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException(
                "Invalid delivery date.");
        }

        if (dto.Garments == null ||
            dto.Garments.Count == 0 ||
            dto.Garments.Count > 100)
        {
            throw new ArgumentException(
                "Order must contain 1 to 100 garments.");
        }

        foreach (var garment in dto.Garments)
        {
            if (garment.StitchingCharges <= 0)
            {
                throw new ArgumentException(
                    "Invalid stitching charges.");
            }

            if (garment.Measurements == null ||
                garment.Measurements.Count == 0 ||
                garment.Measurements.Count > 100)
            {
                throw new ArgumentException(
                    "Garment must contain 1 to 100 measurements.");
            }

            var names = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var measurement in garment.Measurements)
            {
                if (string.IsNullOrWhiteSpace(
                    measurement.MeasurementName))
                {
                    throw new ArgumentException(
                        "Measurement name is required.");
                }

                if (!names.Add(
                    measurement.MeasurementName.Trim()))
                {
                    throw new ArgumentException(
                        "Duplicate measurements are not allowed.");
                }

                if (measurement.MeasurementValue < 0.01m ||
                    measurement.MeasurementValue > 1000m)
                {
                    throw new ArgumentException(
                        "Invalid measurement value.");
                }

                if (measurement.Unit != "Inches" &&
                    measurement.Unit != "Centimeters")
                {
                    throw new ArgumentException(
                        "Invalid measurement unit.");
                }
            }
        }

        var totalAmount = dto.Garments.Sum(
            g => g.StitchingCharges);

        if (dto.AdvanceAmount < 0 ||
            dto.AdvanceAmount > totalAmount)
        {
            throw new ArgumentException(
                "Invalid advance payment.");
        }

        string? customerId = null;

        if (!string.IsNullOrWhiteSpace(dto.CustomerId))
        {
            var customer = await _userManager
                .FindByIdAsync(dto.CustomerId);

            if (customer == null ||
                !await _userManager.IsInRoleAsync(
                    customer, "Customer"))
            {
                throw new KeyNotFoundException(
                    "Customer not found.");
            }

            customerId = customer.Id;
        }

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var order = new Order
        {
            CustomerId = customerId,

            CustomerName = dto.CustomerName.Trim(),

            CustomerPhoneNumber =
                dto.CustomerPhoneNumber.Trim(),

            TailorProfileId = tailor.Id,

            OrderType = "Local",

            UrgentRequestId = null,
            OfferId = null,

            TotalAmount = totalAmount,

            AdvanceAmount = dto.AdvanceAmount,

            DeliveryDate = dto.DeliveryDate,

            Status = "Confirmed",

            CreatedAt = DateTime.UtcNow,

            ConfirmedAt = DateTime.UtcNow
        };

        _db.Set<Order>().Add(order);

        await _db.SaveChangesAsync();

        foreach (var garmentDto in dto.Garments)
        {
            var garment = new OrderGarment
            {
                OrderId = order.Id,

                GarmentType =
                    garmentDto.GarmentType.Trim(),

                StitchingCharges =
                    garmentDto.StitchingCharges,

                Instructions =
                    garmentDto.Instructions?.Trim(),

                Status = "Pending",

                CreatedAt = DateTime.UtcNow
            };

            _db.Set<OrderGarment>().Add(garment);

            await _db.SaveChangesAsync();

            foreach (var measurement in garmentDto.Measurements)
            {
                _db.Set<GarmentMeasurement>().Add(
                    new GarmentMeasurement
                    {
                        OrderGarmentId = garment.Id,

                        MeasurementName =
                            measurement.MeasurementName.Trim(),

                        MeasurementValue =
                            measurement.MeasurementValue,

                        Unit = measurement.Unit,

                        CreatedAt = DateTime.UtcNow
                    });
            }
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapOrderAsync(order);
    }

    // ==========================================
    // GET ALL LOCAL ORDERS
    // ==========================================

    public async Task<List<LocalOrderResponseDto>>
        GetOrdersAsync(string userId)
    {
        var tailor = await GetTailorAsync(userId);

        var orders = await _db.Set<Order>()
            .AsNoTracking()
            .Where(o =>
                o.TailorProfileId == tailor.Id &&
                o.OrderType == "Local")
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var result =
            new List<LocalOrderResponseDto>();

        foreach (var order in orders)
        {
            result.Add(await MapOrderAsync(order));
        }

        return result;
    }

    // ==========================================
    // GET LOCAL ORDER BY ID
    // ==========================================

    public async Task<LocalOrderResponseDto>
        GetOrderByIdAsync(
            string userId,
            int orderId)
    {
        var tailor = await GetTailorAsync(userId);

        var order = await _db.Set<Order>()
            .AsNoTracking()
            .FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                o.TailorProfileId == tailor.Id &&
                o.OrderType == "Local");

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Local order not found.");
        }

        return await MapOrderAsync(order);
    }

    // ==========================================
    // UPDATE PAYMENT
    // LOCAL + MARKETPLACE
    // ==========================================

    public async Task<LocalOrderResponseDto>
        UpdatePaymentAsync(
            string userId,
            int orderId,
            UpdateOrderPaymentDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var order = await _db.Set<Order>()
            .FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                o.TailorProfileId == tailor.Id &&
                (o.OrderType == "Local" ||
                 o.OrderType == "Marketplace"));

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Order not found.");
        }

        if (order.Status == "Details Pending")
        {
            throw new ArgumentException(
                "Complete order details first.");
        }

        if (order.Status == "Cancelled")
        {
            throw new ArgumentException(
                "Cancelled order cannot receive payment.");
        }

        if (dto.PaymentAmount <= 0)
        {
            throw new ArgumentException(
                "Invalid payment amount.");
        }

        if (dto.PaymentAmount > order.RemainingAmount)
        {
            throw new ArgumentException(
                "Payment exceeds remaining balance.");
        }

        order.AdvanceAmount += dto.PaymentAmount;

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapOrderAsync(order);
    }

    // ==========================================
    // UPDATE GARMENT STATUS
    // LOCAL + MARKETPLACE
    // ==========================================

    public async Task<LocalOrderResponseDto>
        UpdateGarmentStatusAsync(
            string userId,
            int orderId,
            int garmentId,
            UpdateGarmentStatusDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var order = await _db.Set<Order>()
            .FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                o.TailorProfileId == tailor.Id &&
                (o.OrderType == "Local" ||
                 o.OrderType == "Marketplace"));

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Order not found.");
        }

        if (order.Status == "Details Pending")
        {
            throw new ArgumentException(
                "Complete order details first.");
        }

        if (order.Status == "Cancelled" ||
            order.Status == "Delivered")
        {
            throw new ArgumentException(
                "Order cannot be updated.");
        }

        var garments = await _db.Set<OrderGarment>()
            .Where(g => g.OrderId == orderId)
            .ToListAsync();

        var garment = garments.FirstOrDefault(
            g => g.Id == garmentId);

        if (garment == null)
        {
            throw new KeyNotFoundException(
                "Garment not found.");
        }

        if (string.IsNullOrWhiteSpace(dto.Status))
        {
            throw new ArgumentException(
                "Garment status is required.");
        }

        var status = dto.Status.Trim();

        var validTransition =
            (garment.Status == "Pending" &&
             status == "In Progress") ||

            (garment.Status == "In Progress" &&
             status == "Ready") ||

            (garment.Status == "Ready" &&
             status == "Delivered");

        if (!validTransition)
        {
            throw new ArgumentException(
                "Invalid garment status transition.");
        }

        garment.Status = status;

        if (status == "Ready")
        {
            garment.ReadyAt = DateTime.UtcNow;
        }

        if (status == "Delivered")
        {
            garment.DeliveredAt = DateTime.UtcNow;
        }

        // Automatically calculate overall order status

        if (garments.All(g =>
            g.Status == "Delivered"))
        {
            order.Status = "Delivered";

            order.DeliveredAt = DateTime.UtcNow;
        }
        else if (garments.All(g =>
            g.Status == "Ready" ||
            g.Status == "Delivered"))
        {
            order.Status = "Ready";
        }
        else if (garments.Any(g =>
            g.Status == "Ready" ||
            g.Status == "Delivered"))
        {
            order.Status = "Partially Ready";
        }
        else if (garments.Any(g =>
            g.Status == "In Progress"))
        {
            order.Status = "In Progress";
        }
        else
        {
            order.Status = "Confirmed";
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapOrderAsync(order);
    }

    // ==========================================
    // CANCEL LOCAL ORDER
    // ==========================================

    public async Task<LocalOrderResponseDto>
        CancelOrderAsync(
            string userId,
            int orderId)
    {
        var tailor = await GetTailorAsync(userId);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var order = await _db.Set<Order>()
            .FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                o.TailorProfileId == tailor.Id &&
                o.OrderType == "Local");

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Order not found.");
        }

        if (order.Status == "Delivered" ||
            order.Status == "Cancelled")
        {
            throw new ArgumentException(
                "Order cannot be cancelled.");
        }

        var garments = await _db.Set<OrderGarment>()
            .Where(g => g.OrderId == orderId)
            .ToListAsync();

        if (garments.Any(g =>
            g.Status == "Delivered"))
        {
            throw new ArgumentException(
                "Order contains delivered garments.");
        }

        order.Status = "Cancelled";

        foreach (var garment in garments)
        {
            garment.Status = "Cancelled";
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapOrderAsync(order);
    }

    // ==========================================
    // SEARCH LOCAL CUSTOMERS
    // ==========================================

    public async Task<List<LocalCustomerResponseDto>>
        SearchCustomersAsync(
            string userId,
            string search)
    {
        var tailor = await GetTailorAsync(userId);

        search = search?.Trim() ?? string.Empty;

        var query = _db.Set<Order>()
            .AsNoTracking()
            .Where(o =>
                o.TailorProfileId == tailor.Id &&
                o.OrderType == "Local" &&
                o.CustomerPhoneNumber != null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var matchingPhones = query
                .Where(o =>
                    (o.CustomerName != null &&
                     o.CustomerName.Contains(search)) ||
                    o.CustomerPhoneNumber!.Contains(search))
                .Select(o => o.CustomerPhoneNumber);

            query = query.Where(o =>
                matchingPhones.Contains(
                    o.CustomerPhoneNumber));
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders
            .GroupBy(o => o.CustomerPhoneNumber)
            .Select(g => new LocalCustomerResponseDto
            {
                CustomerName = g.First().CustomerName,

                CustomerPhoneNumber = g.Key,

                TotalOrders = g.Count(),

                TotalAmount = g
                    .Where(o => o.Status != "Cancelled")
                    .Sum(o => o.TotalAmount),

                TotalPaid = g
                    .Where(o => o.Status != "Cancelled")
                    .Sum(o => o.AdvanceAmount),

                RemainingAmount = g
                    .Where(o => o.Status != "Cancelled")
                    .Sum(o =>
                        o.TotalAmount - o.AdvanceAmount),

                LastOrderDate = g.Max(o => o.CreatedAt)
            })
            .OrderByDescending(c => c.LastOrderDate)
            .ToList();
    }

    // ==========================================
    // CUSTOMER ORDER HISTORY
    // ==========================================

    public async Task<List<LocalOrderResponseDto>>
        GetCustomerHistoryAsync(
            string userId,
            string phoneNumber)
    {
        var tailor = await GetTailorAsync(userId);

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException(
                "Phone number is required.");
        }

        phoneNumber = phoneNumber.Trim();

        var orders = await _db.Set<Order>()
            .AsNoTracking()
            .Where(o =>
                o.TailorProfileId == tailor.Id &&
                o.OrderType == "Local" &&
                o.CustomerPhoneNumber == phoneNumber)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var result =
            new List<LocalOrderResponseDto>();

        foreach (var order in orders)
        {
            result.Add(await MapOrderAsync(order));
        }

        return result;
    }

    // ==========================================
    // COMPLETE MARKETPLACE ORDER DETAILS
    // ==========================================

    public async Task<LocalOrderResponseDto>
        CompleteMarketplaceOrderAsync(
            string userId,
            int orderId,
            CompleteMarketplaceOrderDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var order = await _db.Set<Order>()
            .FirstOrDefaultAsync(o =>
                o.Id == orderId &&
                o.TailorProfileId == tailor.Id &&
                o.OrderType == "Marketplace");

        if (order == null)
        {
            throw new KeyNotFoundException(
                "Marketplace order not found.");
        }

        if (order.Status != "Details Pending")
        {
            throw new ArgumentException(
                "Order details cannot be modified.");
        }

        if (dto.Garments == null ||
            dto.Garments.Count == 0 ||
            dto.Garments.Count > 100)
        {
            throw new ArgumentException(
                "Order must contain 1 to 100 garments.");
        }

        var existingGarments = await _db
            .Set<OrderGarment>()
            .AnyAsync(g => g.OrderId == orderId);

        if (existingGarments)
        {
            throw new ArgumentException(
                "Order already contains garments.");
        }

        var totalAmount = dto.Garments.Sum(
            g => g.StitchingCharges);

        if (totalAmount != order.TotalAmount)
        {
            throw new ArgumentException(
                "Garment charges must match accepted offer price.");
        }

        if (dto.AdvanceAmount < 0 ||
            dto.AdvanceAmount > order.TotalAmount)
        {
            throw new ArgumentException(
                "Invalid advance amount.");
        }

        foreach (var garmentDto in dto.Garments)
        {
            if (garmentDto.StitchingCharges <= 0)
            {
                throw new ArgumentException(
                    "Invalid stitching charges.");
            }

            if (garmentDto.Measurements == null ||
                garmentDto.Measurements.Count == 0 ||
                garmentDto.Measurements.Count > 100)
            {
                throw new ArgumentException(
                    "Invalid garment measurements.");
            }

            var names = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            foreach (var m in garmentDto.Measurements)
            {
                if (string.IsNullOrWhiteSpace(
                    m.MeasurementName) ||
                    !names.Add(m.MeasurementName.Trim()))
                {
                    throw new ArgumentException(
                        "Invalid or duplicate measurement name.");
                }

                if (m.MeasurementValue < 0.01m ||
                    m.MeasurementValue > 1000m)
                {
                    throw new ArgumentException(
                        "Invalid measurement value.");
                }

                if (m.Unit != "Inches" &&
                    m.Unit != "Centimeters")
                {
                    throw new ArgumentException(
                        "Invalid measurement unit.");
                }
            }

            var garment = new OrderGarment
            {
                OrderId = order.Id,

                GarmentType =
                    garmentDto.GarmentType.Trim(),

                StitchingCharges =
                    garmentDto.StitchingCharges,

                Instructions =
                    garmentDto.Instructions?.Trim(),

                Status = "Pending",

                CreatedAt = DateTime.UtcNow
            };

            _db.Set<OrderGarment>().Add(garment);

            await _db.SaveChangesAsync();

            foreach (var measurement in garmentDto.Measurements)
            {
                _db.Set<GarmentMeasurement>().Add(
                    new GarmentMeasurement
                    {
                        OrderGarmentId = garment.Id,

                        MeasurementName =
                            measurement.MeasurementName.Trim(),

                        MeasurementValue =
                            measurement.MeasurementValue,

                        Unit = measurement.Unit,

                        CreatedAt = DateTime.UtcNow
                    });
            }
        }

        order.AdvanceAmount = dto.AdvanceAmount;

        order.Status = "Confirmed";

        order.ConfirmedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapOrderAsync(order);
    }

    // ==========================================
    // MAP ORDER INTO RESPONSE DTO
    // ==========================================

    private async Task<LocalOrderResponseDto>
        MapOrderAsync(Order order)
    {
        var garments = await _db.Set<OrderGarment>()
            .AsNoTracking()
            .Where(g => g.OrderId == order.Id)
            .OrderBy(g => g.Id)
            .ToListAsync();

        var garmentResponses =
            new List<LocalOrderGarmentResponseDto>();

        foreach (var garment in garments)
        {
            var measurements = await _db
                .Set<GarmentMeasurement>()
                .AsNoTracking()
                .Where(m =>
                    m.OrderGarmentId == garment.Id)
                .OrderBy(m => m.Id)
                .Select(m => new MeasurementValueDto
                {
                    MeasurementName =
                        m.MeasurementName,

                    MeasurementValue =
                        m.MeasurementValue,

                    Unit = m.Unit
                })
                .ToListAsync();

            garmentResponses.Add(
                new LocalOrderGarmentResponseDto
                {
                    Id = garment.Id,

                    GarmentType = garment.GarmentType,

                    StitchingCharges =
                        garment.StitchingCharges,

                    Instructions = garment.Instructions,

                    Status = garment.Status,

                    Measurements = measurements
                });
        }

        // Retrieve registered customer information

        AppUser? customer = null;

        if (!string.IsNullOrWhiteSpace(order.CustomerId))
        {
            customer = await _userManager
                .FindByIdAsync(order.CustomerId);
        }

        return new LocalOrderResponseDto
        {
            Id = order.Id,

            TailorProfileId = order.TailorProfileId,

            CustomerId = order.CustomerId,

            CustomerName =
                order.CustomerName ??
                customer?.DisplayName,

            CustomerPhoneNumber =
                order.CustomerPhoneNumber ??
                customer?.PhoneNumber,

            OrderType = order.OrderType,

            TotalAmount = order.TotalAmount,

            AdvanceAmount = order.AdvanceAmount,

            RemainingAmount = order.RemainingAmount,

            DeliveryDate = order.DeliveryDate,

            Status = order.Status,

            CreatedAt = order.CreatedAt,

            Garments = garmentResponses
        };
    }
}