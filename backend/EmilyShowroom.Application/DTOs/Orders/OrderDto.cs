namespace EmilyShowroom.Application.DTOs.Orders;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentReference { get; set; } = string.Empty;
    public DateTime PlacedAtUtc { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
