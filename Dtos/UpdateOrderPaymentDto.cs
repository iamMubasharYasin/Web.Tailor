using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Dtos;

public class UpdateOrderPaymentDto
{
    [Range(0.01, 10000000)]
    public decimal PaymentAmount { get; set; }
}