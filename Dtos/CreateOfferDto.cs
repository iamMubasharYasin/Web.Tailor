using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CreateOfferDto
{
    [Range(1, int.MaxValue)]
    public int UrgentRequestId { get; set; }

    [Range(typeof(decimal), "1", "99999999")]
    public decimal Price { get; set; }

    [Required]
    public DateOnly? EstimatedDelivery { get; set; }

    [StringLength(500)]
    public string? Message { get; set; }
}