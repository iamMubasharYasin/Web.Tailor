using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class SaveCustomerMeasurementProfileDto
{
    [Required]
    public string CustomerId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ProfileName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<MeasurementValueDto> Measurements
    { get; set; } = new();
}