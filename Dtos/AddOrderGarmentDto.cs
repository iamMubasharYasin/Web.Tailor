using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class AddOrderGarmentDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    [Range(0, 99999999)]
    public decimal StitchingCharges { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }

    public int? MeasurementTemplateId { get; set; }

    [Required]
    [MaxLength(100)]
    public List<MeasurementValueDto> Measurements
    { get; set; } = new();
}