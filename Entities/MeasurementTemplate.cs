using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class MeasurementTemplate
{
    [Key]
    public int Id { get; set; }

    // Tailor relationship
    public int? TailorProfileId { get; set; }

    public TailorProfile? TailorProfile { get; set; }

    // Template details
    [Required]
    [StringLength(100)]
    public string TemplateName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    public bool IsSystemTemplate { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}