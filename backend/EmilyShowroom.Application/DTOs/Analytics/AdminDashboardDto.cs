using EmilyShowroom.Application.DTOs.Orders;

namespace EmilyShowroom.Application.DTOs.Analytics;

public class AdminDashboardDto
{
    public decimal TotalSales { get; set; }
    public int TotalProducts { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCustomers { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public List<SalesTrendDto> MonthlyRevenueTrend { get; set; } = new();
    public List<TopProductDto> TopProducts { get; set; } = new();
    public List<OrderDto> RecentOrders { get; set; } = new();
}
