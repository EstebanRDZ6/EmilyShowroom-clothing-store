using EmilyShowroom.Domain.Common;
using EmilyShowroom.Domain.Enums;

namespace EmilyShowroom.Domain.Entities;

public class Opportunity : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal EstimatedValue { get; set; }
    public OpportunityStage Stage { get; set; } = OpportunityStage.Lead;
    public DateTime? ExpectedCloseDateUtc { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Customer? Customer { get; set; }
}
