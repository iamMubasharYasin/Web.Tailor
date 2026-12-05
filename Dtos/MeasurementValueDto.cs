using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class MeasurementValueDto
{
    [Required]
    [StringLength(100)]
    public string MeasurementName { get; set; } = string.Empty;

    [Range(0.01, 1000)]
    public decimal MeasurementValue { get; set; }

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "Inches";
}