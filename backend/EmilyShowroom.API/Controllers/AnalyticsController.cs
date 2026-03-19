using EmilyShowroom.Application.DTOs.Analytics;
using EmilyShowroom.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmilyShowroom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Authorization.AuthorizationPolicies.AdminOnly)]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<AdminDashboardDto>> GetDashboard(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetAdminDashboardAsync(cancellationToken));
    }

    [HttpGet("sales-growth")]
    public async Task<ActionResult<IReadOnlyList<SalesTrendDto>>> GetSalesGrowth(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetSalesGrowthAsync(cancellationToken));
    }

    [HttpGet("top-products")]
    public async Task<ActionResult<IReadOnlyList<TopProductDto>>> GetTopProducts(CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetTopProductsAsync(cancellationToken));
    }
}
