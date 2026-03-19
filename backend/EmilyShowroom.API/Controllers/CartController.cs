using EmilyShowroom.Application.DTOs.Cart;
using EmilyShowroom.Application.DTOs.Orders;
using EmilyShowroom.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmilyShowroom.API.Controllers;

[ApiController]
[Route("api/customers/{customerId:guid}/cart")]
[Authorize(Policy = Authorization.AuthorizationPolicies.AdminOrCustomerOwner)]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<CartDto>> Get(Guid customerId, CancellationToken cancellationToken)
    {
        return Ok(await _cartService.GetByCustomerIdAsync(customerId, cancellationToken));
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddItem(Guid customerId, [FromBody] AddCartItemDto request, CancellationToken cancellationToken)
    {
        return Ok(await _cartService.AddItemAsync(customerId, request, cancellationToken));
    }

    [HttpPut("items/{cartItemId:guid}")]
    public async Task<ActionResult<CartDto>> UpdateItem(Guid customerId, Guid cartItemId, [FromBody] UpdateCartItemDto request, CancellationToken cancellationToken)
    {
        return Ok(await _cartService.UpdateItemAsync(customerId, cartItemId, request, cancellationToken));
    }

    [HttpDelete("items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid customerId, Guid cartItemId, CancellationToken cancellationToken)
    {
        await _cartService.RemoveItemAsync(customerId, cartItemId, cancellationToken);
        return NoContent();
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<OrderDto>> Checkout(Guid customerId, CancellationToken cancellationToken)
    {
        return Ok(await _cartService.CheckoutAsync(customerId, cancellationToken));
    }
}
