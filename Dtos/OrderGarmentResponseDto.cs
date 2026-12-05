namespace WebTailor.Api.Dtos;

public class OrderGarmentResponseDto
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string GarmentType { get; set; } = string.Empty;

    public decimal StitchingCharges { get; set; }

    public string? Instructions { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? ReadyAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public List<MeasurementValueDto> Measurements
    { get; set; } = new();
}