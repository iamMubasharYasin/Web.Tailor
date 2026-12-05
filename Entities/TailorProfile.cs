using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class TailorProfile
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public AppUser User { get; set; } = null!;

    [Required]
    public string ShopName { get; set; } = string.Empty;

    [Required]
    public string ShopAddress { get; set; } = string.Empty;

    public string City { get; set; } = "Kotli";

    public string? OpeningHours { get; set; }

    public string? ShopPhotoUrl { get; set; }

    public string? GoogleMapsUrl { get; set; }

    public string ApprovalStatus { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}