using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class GarmentMeasurement
{
    [Key]
    public int Id { get; set; }

    // Order garment relationship
    public int OrderGarmentId { get; set; }

    public OrderGarment OrderGarment { get; set; } = null!;

    // Measurement details
    [Required]
    [StringLength(100)]
    public string MeasurementName { get; set; } = string.Empty;

    public decimal MeasurementValue { get; set; }

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "Inches";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}