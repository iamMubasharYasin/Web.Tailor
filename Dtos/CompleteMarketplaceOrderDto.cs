using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CompleteMarketplaceOrderDto
{
    [Range(0, 10000000)]
    public decimal AdvanceAmount { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<LocalOrderGarmentDto> Garments
    { get; set; } = new();
}