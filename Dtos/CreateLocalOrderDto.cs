using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CreateLocalOrderDto
{
    public string? CustomerId { get; set; }

    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(20)]
    public string CustomerPhoneNumber { get; set; } = string.Empty;

    [Range(0, 10000000)]
    public decimal AdvanceAmount { get; set; }

    [Required]
    public DateOnly DeliveryDate { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<LocalOrderGarmentDto> Garments
    { get; set; } = new();
}

public class LocalOrderGarmentDto
{
    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    [Range(1, 1000000)]
    public decimal StitchingCharges { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<MeasurementValueDto> Measurements
    { get; set; } = new();
}