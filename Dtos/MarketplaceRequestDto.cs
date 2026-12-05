namespace WebTailor.Api.Dtos;

public class MarketplaceRequestDto
{
    public int Id { get; set; }

    public string GarmentType { get; set; } = string.Empty;

    public DateOnly Deadline { get; set; }

    public decimal Budget { get; set; }

    public string? Instructions { get; set; }

    public string Status { get; set; } = string.Empty;
}