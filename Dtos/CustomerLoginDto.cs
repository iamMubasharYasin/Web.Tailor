using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class CustomerLoginDto
{
    [Required, RegularExpression(@"^03[0-9]{9}$")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; set; } = string.Empty;
}