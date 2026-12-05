using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class CustomerMeasurementProfile
{
    [Key]
    public int Id { get; set; }

    // Tailor relationship
    public int TailorProfileId { get; set; }

    public TailorProfile TailorProfile { get; set; } = null!;

    // Registered customer relationship
    public string? CustomerId { get; set; }

    public AppUser? Customer { get; set; }

    // Profile details
    [Required]
    [StringLength(100)]
    public string ProfileName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}