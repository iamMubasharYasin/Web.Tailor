using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTailor.Api.Entities;

public class Order
{
    [Key]
    public int Id { get; set; }

    // Urgent request relationship
    public int? UrgentRequestId { get; set; }

    public UrgentRequest? UrgentRequest { get; set; }

    // Accepted offer relationship
    public int? OfferId { get; set; }

    public Offer? Offer { get; set; }

    // Customer relationship
    public string? CustomerId { get; set; }

    public AppUser? Customer { get; set; }

    // Tailor relationship
    public int TailorProfileId { get; set; }

    public TailorProfile TailorProfile { get; set; } = null!;

    // Order source
    public string OrderType { get; set; } = "Marketplace";

    // Payment details
    public decimal TotalAmount { get; set; }

    public decimal AdvanceAmount { get; set; }

    [NotMapped]
    public decimal RemainingAmount =>
        TotalAmount - AdvanceAmount;

    // Delivery details
    public DateOnly DeliveryDate { get; set; }

    public string Status { get; set; } = "Details Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    [StringLength(100)]
    public string? CustomerName { get; set; }

    [StringLength(20)]
    public string? CustomerPhoneNumber { get; set; }
}