using EmilyShowroom.Domain.Common;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Total { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public string PaymentReference { get; set; } = string.Empty;
    public DateTime PlacedAtUtc { get; set; } = DateTime.UtcNow;
    public Customer? Customer { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
