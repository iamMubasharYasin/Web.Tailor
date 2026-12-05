using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class RegisterCustomerDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string DisplayName { get; set; } = string.Empty;

    [Required, RegularExpression(@"^03[0-9]{9}$")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}