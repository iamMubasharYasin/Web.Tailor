namespace WebTailor.Api.Dtos;

public class LocalOrderResponseDto
{
    public int Id { get; set; }

    public int TailorProfileId { get; set; }

    public string? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerPhoneNumber { get; set; }

    public string OrderType { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public decimal AdvanceAmount { get; set; }

    public decimal RemainingAmount { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<LocalOrderGarmentResponseDto> Garments
    { get; set; } = new();
}

public class LocalOrderGarmentResponseDto
{
    public int Id { get; set; }

    public string GarmentType { get; set; } = string.Empty;

    public decimal StitchingCharges { get; set; }

    public string? Instructions { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<MeasurementValueDto> Measurements
    { get; set; } = new();
}