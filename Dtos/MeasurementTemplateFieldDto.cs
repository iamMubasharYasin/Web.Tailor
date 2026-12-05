using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class MeasurementTemplateFieldDto
{
    [Required]
    [StringLength(100)]
    public string FieldName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "Inches";

    public bool IsRequired { get; set; } = true;

    [Range(1, 100)]
    public int DisplayOrder { get; set; }
}