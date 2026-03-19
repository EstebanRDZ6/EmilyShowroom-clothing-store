using EmilyShowroom.Application.DTOs.Cart;
using EmilyShowroom.Application.DTOs.Orders;

namespace EmilyShowroom.Application.Interfaces.Services;

public interface ICartService
{
    Task<CartDto> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<CartDto> AddItemAsync(Guid customerId, AddCartItemDto request, CancellationToken cancellationToken = default);
    Task<CartDto> UpdateItemAsync(Guid customerId, Guid cartItemId, UpdateCartItemDto request, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(Guid customerId, Guid cartItemId, CancellationToken cancellationToken = default);
    Task<OrderDto> CheckoutAsync(Guid customerId, CancellationToken cancellationToken = default);
}
