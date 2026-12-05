namespace WebTailor.Api.Dtos;

public class LocalCustomerResponseDto
{
    public string? CustomerName { get; set; }

    public string? CustomerPhoneNumber { get; set; }

    public int TotalOrders { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal TotalPaid { get; set; }

    public decimal RemainingAmount { get; set; }

    public DateTime LastOrderDate { get; set; }
}