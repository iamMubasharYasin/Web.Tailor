using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class Offer
{
    [Key]
    public int Id { get; set; }

    // Urgent request relationship
    public int UrgentRequestId { get; set; }

    public UrgentRequest UrgentRequest { get; set; } = null!;

    // Tailor relationship
    public int TailorProfileId { get; set; }

    public TailorProfile TailorProfile { get; set; } = null!;

    // Offer details
    public decimal Price { get; set; }

    public DateOnly EstimatedDelivery { get; set; }

    public string? Message { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}