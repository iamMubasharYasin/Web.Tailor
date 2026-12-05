namespace WebTailor.Api.Dtos;

public class TailorDashboardResponseDto
{
    public int TotalOrders { get; set; }
    public int LocalOrders { get; set; }
    public int MarketplaceOrders { get; set; }

    public int PendingOrders { get; set; }
    public int InProgressOrders { get; set; }
    public int PartiallyReadyOrders { get; set; }
    public int ReadyOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public int CancelledOrders { get; set; }

    public int TotalCustomers { get; set; }
    public int TotalGarments { get; set; }

    public decimal TotalRevenue { get; set; }
    public decimal TotalReceived { get; set; }
    public decimal RemainingAmount { get; set; }

    public int TotalReviews { get; set; }
    public double AverageRating { get; set; }
}