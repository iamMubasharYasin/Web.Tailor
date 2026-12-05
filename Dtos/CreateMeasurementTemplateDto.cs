using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CreateMeasurementTemplateDto
{
    [Required]
    [StringLength(100)]
    public string TemplateName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<MeasurementTemplateFieldDto> Fields
    { get; set; } = new();
}