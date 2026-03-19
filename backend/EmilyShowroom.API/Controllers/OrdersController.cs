using System.Security.Claims;
using EmilyShowroom.Application.DTOs.Orders;
using EmilyShowroom.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmilyShowroom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [Authorize(Policy = Authorization.AuthorizationPolicies.AdminOnly)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _orderService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Authorization.AuthorizationPolicies.AdminOrOrderOwner)]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _orderService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("Admin"))
        {
            var customerClaim = User.FindFirstValue("customer_id");
            if (!Guid.TryParse(customerClaim, out var customerId) || customerId != request.CustomerId)
            {
                return Forbid();
            }
        }

        var order = await _orderService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = Authorization.AuthorizationPolicies.AdminOnly)]
    public async Task<ActionResult<OrderDto>> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto request, CancellationToken cancellationToken)
    {
        return Ok(await _orderService.UpdateStatusAsync(id, request, cancellationToken));
    }
}
