using EmilyShowroom.Domain.Common;

namespace EmilyShowroom.Domain.Entities;

public class ContactMessage : BaseEntity
{
    public Guid? CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Customer? Customer { get; set; }
}
