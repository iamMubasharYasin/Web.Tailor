using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class TailorRegisterDto
{
    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^03[0-9]{9}$")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string ShopName { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string ShopAddress { get; set; } = string.Empty;

    public string? OpeningHours { get; set; }

    public string? GoogleMapsUrl { get; set; }
}