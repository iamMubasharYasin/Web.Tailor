using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CreateUrgentRequestDto
{
    [Required, StringLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    public DateOnly Deadline { get; set; }

    [Range(typeof(decimal), "1", "9999999999.99")]
    public decimal Budget { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }
}
