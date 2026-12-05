using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class Review
{
    [Key]
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public string CustomerId { get; set; } = string.Empty;
    public AppUser Customer { get; set; } = null!;

    public int TailorProfileId { get; set; }
    public TailorProfile TailorProfile { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}