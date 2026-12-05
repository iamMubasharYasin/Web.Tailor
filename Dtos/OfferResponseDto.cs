namespace WebTailor.Api.Dtos;

public class OfferResponseDto
{
    public int Id { get; set; }

    public int UrgentRequestId { get; set; }

    public int TailorProfileId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public DateOnly EstimatedDelivery { get; set; }

    public string? Message { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}