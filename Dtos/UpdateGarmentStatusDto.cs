using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class UpdateGarmentStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}