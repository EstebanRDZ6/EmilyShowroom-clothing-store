using EmilyShowroom.Domain.Common;

namespace EmilyShowroom.Domain.Entities;

public class Cart : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
