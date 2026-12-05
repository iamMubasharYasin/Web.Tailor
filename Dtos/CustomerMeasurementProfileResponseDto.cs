namespace WebTailor.Api.Dtos;

public class CustomerMeasurementProfileResponseDto
{
    public int Id { get; set; }

    public int TailorProfileId { get; set; }

    public string? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string ProfileName { get; set; } = string.Empty;

    public string GarmentType { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public List<MeasurementValueDto> Measurements
    { get; set; } = new();
}