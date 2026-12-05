namespace WebTailor.Api.Dtos;

public class OrderResponseDto
{
    public int Id { get; set; }

    public int? UrgentRequestId { get; set; }

    public int? OfferId { get; set; }

    public string? CustomerName { get; set; }

    public int TailorProfileId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string? GarmentType { get; set; }

    public string OrderType { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public decimal AdvanceAmount { get; set; }

    public decimal RemainingAmount { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }
}