using EmilyShowroom.Application.DTOs.Analytics;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Application.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderService _orderService;

    public AnalyticsService(IUnitOfWork unitOfWork, IOrderService orderService)
    {
        _unitOfWork = unitOfWork;
        _orderService = orderService;
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.GetOrdersWithDetailsAsync(cancellationToken);
        var products = await _unitOfWork.Products.GetCatalogAsync(cancellationToken);
        var customers = await _unitOfWork.Customers.GetCustomersWithDetailsAsync(cancellationToken);

        return new AdminDashboardDto
        {
            TotalSales = orders.Where(item => item.Status != OrderStatus.Cancelled).Sum(item => item.Total),
            TotalProducts = products.Count,
            TotalOrders = orders.Count,
            TotalCustomers = customers.Count,
            MonthlyRevenue = orders.Where(item => item.PlacedAtUtc.Month == DateTime.UtcNow.Month && item.PlacedAtUtc.Year == DateTime.UtcNow.Year && item.Status != OrderStatus.Cancelled).Sum(item => item.Total),
            MonthlyRevenueTrend = (await GetSalesGrowthAsync(cancellationToken)).ToList(),
            TopProducts = (await GetTopProductsAsync(cancellationToken)).ToList(),
            RecentOrders = (await _orderService.GetAllAsync(cancellationToken)).Take(5).ToList()
        };
    }

    public async Task<IReadOnlyList<SalesTrendDto>> GetSalesGrowthAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.GetOrdersWithDetailsAsync(cancellationToken);
        return Enumerable.Range(0, 6)
            .Select(offset => DateTime.UtcNow.AddMonths(-offset))
            .OrderBy(date => date)
            .Select(date => new SalesTrendDto
            {
                Label = date.ToString("MMM yyyy"),
                Value = orders.Where(item => item.Status != OrderStatus.Cancelled && item.PlacedAtUtc.Month == date.Month && item.PlacedAtUtc.Year == date.Year).Sum(item => item.Total)
            })
            .ToList();
    }

    public async Task<IReadOnlyList<TopProductDto>> GetTopProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.GetCatalogAsync(cancellationToken);
        return products
            .OrderByDescending(item => item.SalesCount)
            .Take(5)
            .Select(item => new TopProductDto
            {
                Name = item.Name,
                UnitsSold = item.SalesCount,
                Revenue = item.SalesCount * item.Price
            })
            .ToList();
    }
}
