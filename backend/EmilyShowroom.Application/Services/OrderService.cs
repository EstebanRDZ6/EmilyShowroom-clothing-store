using AutoMapper;
using EmilyShowroom.Application.Common;
using EmilyShowroom.Application.DTOs.Orders;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Entities;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.GetOrdersWithDetailsAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<OrderDto>>(orders.OrderByDescending(item => item.PlacedAtUtc).ToList());
    }

    public async Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.GetOrdersWithDetailsAsync(cancellationToken);
        var order = orders.FirstOrDefault(item => item.Id == id) ?? throw new NotFoundException("Order not found.");
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto request, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken) ?? throw new BadRequestException("Customer not found.");
        var products = await _unitOfWork.Products.GetCatalogAsync(cancellationToken);

        var order = new Order
        {
            CustomerId = request.CustomerId,
            ShippingAddress = request.ShippingAddress,
            PaymentReference = $"SIM-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Status = OrderStatus.Paid,
            PlacedAtUtc = DateTime.UtcNow
        };

        foreach (var item in request.Items)
        {
            var product = products.FirstOrDefault(productItem => productItem.Id == item.ProductId)
                ?? throw new BadRequestException($"Product {item.ProductId} not found.");

            if (product.Stock < item.Quantity)
            {
                throw new BadRequestException($"Insufficient stock for product {product.Name}.");
            }

            product.Stock -= item.Quantity;
            product.SalesCount += item.Quantity;
            product.UpdatedAtUtc = DateTime.UtcNow;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });

            order.Total += product.Price * item.Quantity;
            _unitOfWork.Products.Update(product);
        }

        customer.LifetimeValue += order.Total;
        customer.Status = CustomerStatus.Active;
        customer.UpdatedAtUtc = DateTime.UtcNow;

        await _unitOfWork.Orders.AddAsync(order, cancellationToken);
        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(order.Id, cancellationToken);
    }

    public async Task<OrderDto> UpdateStatusAsync(Guid id, UpdateOrderStatusDto request, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Order not found.");
        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var parsedStatus))
        {
            throw new BadRequestException("Invalid order status.");
        }

        order.Status = parsedStatus;
        order.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }
}
