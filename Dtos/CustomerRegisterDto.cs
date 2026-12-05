using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CustomerRegisterDto
{
    [Required]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^03[0-9]{9}$")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}
