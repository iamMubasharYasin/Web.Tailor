using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class CustomerMeasurementValue
{
    [Key]
    public int Id { get; set; }

    // Measurement profile relationship
    public int CustomerMeasurementProfileId { get; set; }

    public CustomerMeasurementProfile CustomerMeasurementProfile
    { get; set; } = null!;

    // Measurement details
    [Required]
    [StringLength(100)]
    public string MeasurementName { get; set; } = string.Empty;

    public decimal MeasurementValue { get; set; }

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "Inches";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}