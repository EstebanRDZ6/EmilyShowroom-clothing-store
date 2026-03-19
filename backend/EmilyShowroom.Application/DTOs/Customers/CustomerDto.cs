namespace EmilyShowroom.Application.DTOs.Customers;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal LifetimeValue { get; set; }
    public int OrderCount { get; set; }
}
