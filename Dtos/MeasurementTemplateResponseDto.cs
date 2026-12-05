namespace WebTailor.Api.Dtos;

public class MeasurementTemplateResponseDto
{
    public int Id { get; set; }

    public int? TailorProfileId { get; set; }

    public string TemplateName { get; set; } = string.Empty;

    public string GarmentType { get; set; } = string.Empty;

    public bool IsSystemTemplate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<MeasurementTemplateFieldDto> Fields
    { get; set; } = new();
}