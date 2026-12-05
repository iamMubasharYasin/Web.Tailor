namespace WebTailor.Api.Dtos;

public class InvoiceResponseDto
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public int OrderId { get; set; }

    public int TailorProfileId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerPhoneNumber { get; set; }

    public string OrderType { get; set; } = string.Empty;

    public string OrderStatus { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public DateTime GeneratedAt { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal AmountReceived { get; set; }

    public decimal RemainingAmount { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;

    public List<InvoiceItemDto> Items { get; set; } = new();
}

public class InvoiceItemDto
{
    public int GarmentId { get; set; }

    public string GarmentType { get; set; } = string.Empty;

    public decimal StitchingCharges { get; set; }

    public string? Instructions { get; set; }

    public string Status { get; set; } = string.Empty;
}