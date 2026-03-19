using AutoMapper;
using EmilyShowroom.Application.Common;
using EmilyShowroom.Application.DTOs.Cart;
using EmilyShowroom.Application.DTOs.Orders;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Entities;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CartDto> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(customerId, cancellationToken);
        return _mapper.Map<CartDto>(cart);
    }

    public async Task<CartDto> AddItemAsync(Guid customerId, AddCartItemDto request, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(customerId, cancellationToken);
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken) ?? throw new NotFoundException("Product not found.");

        if (product.Stock < request.Quantity)
        {
            throw new BadRequestException("Insufficient stock.");
        }

        var existingItem = cart.Items.FirstOrDefault(item => item.ProductId == request.ProductId);
        if (existingItem is null)
        {
            cart.Items.Add(new CartItem
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }
        else
        {
            existingItem.Quantity += request.Quantity;
        }

        cart.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CartDto>(cart);
    }

    public async Task<CartDto> UpdateItemAsync(Guid customerId, Guid cartItemId, UpdateCartItemDto request, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(customerId, cancellationToken);
        var cartItem = cart.Items.FirstOrDefault(item => item.Id == cartItemId) ?? throw new NotFoundException("Cart item not found.");
        var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId, cancellationToken) ?? throw new NotFoundException("Product not found.");

        if (product.Stock < request.Quantity)
        {
            throw new BadRequestException("Insufficient stock.");
        }

        cartItem.Quantity = request.Quantity;
        cart.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CartDto>(cart);
    }

    public async Task RemoveItemAsync(Guid customerId, Guid cartItemId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(customerId, cancellationToken);
        var cartItem = cart.Items.FirstOrDefault(item => item.Id == cartItemId) ?? throw new NotFoundException("Cart item not found.");
        cart.Items.Remove(cartItem);
        cart.UpdatedAtUtc = DateTime.UtcNow;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<OrderDto> CheckoutAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(customerId, cancellationToken);
        if (!cart.Items.Any())
        {
            throw new BadRequestException("Cart is empty.");
        }

        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId, cancellationToken) ?? throw new NotFoundException("Customer not found.");
        var products = await _unitOfWork.Products.GetCatalogAsync(cancellationToken);

        var order = new Order
        {
            CustomerId = customerId,
            ShippingAddress = "Simulated online checkout",
            PaymentReference = $"SIM-CART-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Status = OrderStatus.Paid,
            PlacedAtUtc = DateTime.UtcNow
        };

        foreach (var cartItem in cart.Items)
        {
            var product = products.FirstOrDefault(item => item.Id == cartItem.ProductId) ?? throw new NotFoundException("Product not found.");
            if (product.Stock < cartItem.Quantity)
            {
                throw new BadRequestException($"Insufficient stock for product {product.Name}.");
            }

            product.Stock -= cartItem.Quantity;
            product.SalesCount += cartItem.Quantity;
            product.UpdatedAtUtc = DateTime.UtcNow;
            _unitOfWork.Products.Update(product);

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = cartItem.Quantity,
                UnitPrice = product.Price
            });

            order.Total += product.Price * cartItem.Quantity;
        }

        customer.LifetimeValue += order.Total;
        customer.Status = CustomerStatus.Active;
        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.Orders.AddAsync(order, cancellationToken);

        cart.Items.Clear();
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var savedOrder = await _unitOfWork.Orders.GetOrdersWithDetailsAsync(cancellationToken);
        return _mapper.Map<OrderDto>(savedOrder.First(item => item.Id == order.Id));
    }

    private async Task<Cart> GetOrCreateCartAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(customerId, cancellationToken) ?? throw new NotFoundException("Customer not found.");
        var cart = await _unitOfWork.Carts.GetByCustomerIdAsync(customerId, cancellationToken);
        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart
        {
            CustomerId = customerId,
            Customer = customer
        };

        await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (await _unitOfWork.Carts.GetByCustomerIdAsync(customerId, cancellationToken))!;
    }
}
