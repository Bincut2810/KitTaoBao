namespace KitTaoBao.Application.DTOs.Admin;

public class DashboardStatsDto
{
    public int TotalOrders { get; set; }
    public int PendingPaymentOrders { get; set; }
    public int WaitingConfirmationOrders { get; set; }
    public int ProcessingOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalProducts { get; set; }
    public List<RecentOrderDto> RecentOrders { get; set; } = new();
}
