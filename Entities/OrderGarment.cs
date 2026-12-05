using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class OrderGarment
{
    [Key]
    public int Id { get; set; }

    // Order relationship
    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;

    // Garment details
    [Required]
    [StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    public decimal StitchingCharges { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }

    // Individual garment status
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadyAt { get; set; }

    public DateTime? DeliveredAt { get; set; }
}