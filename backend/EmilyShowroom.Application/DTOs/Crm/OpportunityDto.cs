namespace EmilyShowroom.Application.DTOs.Crm;

public class OpportunityDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal EstimatedValue { get; set; }
    public string Stage { get; set; } = string.Empty;
    public DateTime? ExpectedCloseDateUtc { get; set; }
    public string Notes { get; set; } = string.Empty;
}
