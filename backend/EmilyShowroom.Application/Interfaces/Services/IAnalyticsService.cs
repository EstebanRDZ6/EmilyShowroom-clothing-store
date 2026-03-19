using EmilyShowroom.Application.DTOs.Analytics;

namespace EmilyShowroom.Application.Interfaces.Services;

public interface IAnalyticsService
{
    Task<AdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalesTrendDto>> GetSalesGrowthAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TopProductDto>> GetTopProductsAsync(CancellationToken cancellationToken = default);
}
