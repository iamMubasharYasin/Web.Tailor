using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CreateReviewDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }
}