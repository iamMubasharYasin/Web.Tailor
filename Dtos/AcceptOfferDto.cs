using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class AcceptOfferDto
{
    [Range(1, int.MaxValue)]
    public int OfferId { get; set; }
}