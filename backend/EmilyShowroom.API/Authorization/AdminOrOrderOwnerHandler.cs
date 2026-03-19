using System.Security.Claims;
using EmilyShowroom.Application.Interfaces.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmilyShowroom.API.Authorization;

public class AdminOrOrderOwnerHandler : AuthorizationHandler<AdminOrOrderOwnerRequirement>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminOrOrderOwnerHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminOrOrderOwnerRequirement requirement)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return;
        }

        var customerClaim = context.User.FindFirstValue("customer_id");
        if (!Guid.TryParse(customerClaim, out var customerId))
        {
            return;
        }

        var routeOrderId = GetRouteValue(context, "id") ?? GetRouteValue(context, "orderId");
        if (!Guid.TryParse(routeOrderId, out var orderId))
        {
            return;
        }

        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order != null && order.CustomerId == customerId)
        {
            context.Succeed(requirement);
        }
    }

    private static string? GetRouteValue(AuthorizationHandlerContext context, string key)
    {
        return context.Resource switch
        {
            HttpContext httpContext when httpContext.Request.RouteValues.TryGetValue(key, out var value) => value?.ToString(),
            AuthorizationFilterContext mvcContext when mvcContext.RouteData.Values.TryGetValue(key, out var value) => value?.ToString(),
            _ => null
        };
    }
}