using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmilyShowroom.API.Authorization;

public class AdminOrCustomerOwnerHandler : AuthorizationHandler<AdminOrCustomerOwnerRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminOrCustomerOwnerRequirement requirement)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var customerClaim = context.User.FindFirstValue("customer_id");
        if (string.IsNullOrWhiteSpace(customerClaim))
        {
            return Task.CompletedTask;
        }

        var routeCustomerId = GetRouteValue(context, "customerId");
        if (routeCustomerId != null && string.Equals(routeCustomerId, customerClaim, StringComparison.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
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