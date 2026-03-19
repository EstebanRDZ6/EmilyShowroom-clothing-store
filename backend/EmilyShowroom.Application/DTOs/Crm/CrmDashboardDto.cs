namespace EmilyShowroom.Application.DTOs.Crm;

public class CrmDashboardDto
{
    public int TotalCustomers { get; set; }
    public int ActiveOpportunities { get; set; }
    public decimal ProjectedSalesVolume { get; set; }
    public List<OpportunityDto> Pipeline { get; set; } = new();
}
