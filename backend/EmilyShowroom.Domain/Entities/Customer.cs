using EmilyShowroom.Domain.Common;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Domain.Entities;

public class Customer : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public CustomerStatus Status { get; set; } = CustomerStatus.Prospect;
    public decimal LifetimeValue { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    public ICollection<ContactMessage> ContactMessages { get; set; } = new List<ContactMessage>();
    public Cart? Cart { get; set; }
    public AppUser? User { get; set; }
}
